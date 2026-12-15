//
// Copyright © 2025 Embrace Mobile, Inc. All rights reserved.
//
// Created for internal use by the Embrace Unity SDK. Edit at your own risk.
//

// NOTE: this is essentially identical to SpanRepository.Swift in the Embrace
// React Native SDK. See: https://github.com/embrace-io/embrace-react-native-sdk/blob/v5.2.0/packages/core/ios/SpanRepository.swift

import Foundation
import OSLog
import EmbraceIO

// Should not get hit under normal circumstances, add as a guard against misinstrumentation
private let MAX_STORED_SPANS = 10000

class SpanRepository {

    private var log = OSLog(subsystem: "Embrace", category: "SpanRepository")
    
    private struct SpanData {
        var activeSpans = [String: EmbraceSpan]()
        var completedSpans = [String: EmbraceSpan]()
    }
    private var spanData = SpanData()
    private let lock = NSLock()

    private func withLock<T>(_ body: (inout SpanData) -> T) -> T {
        lock.lock()
        defer { lock.unlock() }
        return body(&spanData)
    }
    
    init() {
        NotificationCenter.default.addObserver(
            self,
            selector: #selector(onSessionEnded),
            name: Notification.Name.embraceSessionPartWillEnd,
            object: nil)
    }

    deinit {
        NotificationCenter.default.removeObserver(self)
    }

    func get(spanId: String) -> EmbraceSpan? {
        withLock {
            guard let span = $0.activeSpans[spanId] else {
                return $0.completedSpans[spanId]
            }
            return span
        }
    }

    func spanStarted(span: EmbraceSpan) -> String {
        withLock {
            guard $0.activeSpans.count <= MAX_STORED_SPANS else {
                os_log("Embrace SpanRepository.swift --> Too many active spans being tracked. Ignoring new active span. Please consider reducing the number of spans being tracked.",
                       log: self.log,
                       type: .error)
                return ""
            }

            let key = getKey(span: span)
            $0.activeSpans.updateValue(span, forKey: key)
            return key
        }
    }

    func spanEnded(span: EmbraceSpan) {
        let key = getKey(span: span)
        withLock {
            $0.activeSpans.removeValue(forKey: key)
            guard $0.completedSpans.count <= MAX_STORED_SPANS else {
                os_log("Embrace SpanRepository.swift --> Too many completed spans being tracked. Ignoring new completed span. Please consider reducing the number of spans being tracked.",
                       log: self.log,
                       type: .error)
                return
            }
            $0.completedSpans.updateValue(span, forKey: key)
        }
    }

    @objc func onSessionEnded() {
        withLock {
            $0.completedSpans.removeAll()
        }
    }

    private func getKey(span: EmbraceSpan) -> String {
        return "\(span.context.spanId)_\(span.context.traceId)"
    }
}
