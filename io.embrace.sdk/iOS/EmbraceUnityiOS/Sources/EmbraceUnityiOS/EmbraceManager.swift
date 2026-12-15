//
// Copyright © 2025 Embrace Mobile, Inc. All rights reserved.
//
// Created for internal use by the Embrace Unity SDK. Edit at your own risk.
//

import Foundation
import OSLog
import EmbraceIO

public class EmbraceManager: NSObject {
    private static let log = OSLog(subsystem: "Embrace", category: "UnityiOSNativeEmbraceManager")
    private static var spanRepository = SpanRepository()

    // NOTE: appGroupId was removed from the Apple SDK in 7.0 and has no replacement.
    // The parameter is kept so the C entry point used by the C# layer is unchanged; it is ignored.
    static func startNativeSDK(
        appId: String,
        config: ConfigOptions,
        appGroupId: String?,
        endpoints: (baseUrl: String, devBaseUrl: String, configBaseUrl: String)?,
        ignoredURLs: [String] = []
    ) -> Bool {
        do {
            let crashReporter: EmbraceIO.CrashReporter =
                config.contains(.DisableEmbraceCrashReporter) ? .none : .embrace

            let urlSessionOptions = URLSessionCaptureService.Options(
                requestsDataSource: nil,
                ignoredURLs: ignoredURLs
            )

            let builder = CaptureServicesOptionsBuilder()
                .addDefaults()
                .addUrlSessionCaptureService(withOptions: urlSessionOptions)

            #if canImport(UIKit) && !os(watchOS)
            if config.contains(.DisableEmbraceNativeViewCaptureService) {
                builder.remove(embraceType: .view)
            }
            #endif

            if !config.contains(.DisableEmbraceNativePushNotificationCaptureSerivce) {
                builder.addPushNotificationCaptureService(withOptions: PushNotificationCaptureService.Options())
            }

            // developmentBaseURL was dropped in 7.0 (it was already a no-op).
            var _endpoints: EmbraceEndpoints? = nil
            if let endpoints {
                _endpoints = EmbraceEndpoints(
                    baseURL: endpoints.baseUrl,
                    configBaseURL: endpoints.configBaseUrl
                )
            }

            let options = EmbraceIO.Options.withAppId(
                appId,
                platform: .unity,
                endpoints: _endpoints,
                captureServices: builder.build(),
                crashReporter: crashReporter
            )

            try EmbraceIO.start(options: options)
            return true
        } catch {
            os_log("Error starting Native Embrace SDK %{public}@", log: log, type: .error, error.localizedDescription)
            return false
        }
    }

    static func isStarted() -> Bool {
        return EmbraceIO.shared.state == .started
    }

    static func sdkVersion() -> String {
        return EmbraceIO.sdkVersion
    }

    static func crash() {
        EmbraceCrashHelper.crash()
    }

    // NOTE: In 7.0 this ends the current user session and immediately starts a new one
    // (rate-limited by the SDK to once every 5 seconds).
    static func endCurrentSession() {
        EmbraceIO.shared.endUserSession()
    }

    static func getDeviceId() -> String? {
        return EmbraceIO.shared.deviceId
    }

    static func getCurrentSessionId() -> String? {
        return EmbraceIO.shared.currentUserSessionId
    }

    static func getLastRunEndState() -> EmbraceLastRunEndState? {
        return EmbraceIO.shared.lastRunEndState()
    }

    static func setUserIdentifier(userIdentifier: String) {
        EmbraceIO.shared.userIdentifier = userIdentifier
    }

    static func clearUserIdentifier() {
        EmbraceIO.shared.userIdentifier = nil
    }

    static func addBreadCrumb(event: String) {
        EmbraceIO.shared.addBreadcrumb(event)
    }

    // userName and userEmail were removed from the Apple SDK in 7.0 with no replacement.
    // These are kept as no-ops so the C# API surface is unchanged.
    static func setUsername(userName: String) {
        logRemovedApi("SetUsername")
    }

    static func clearUsername() {
        logRemovedApi("ClearUsername")
    }

    static func setUserEmail(userEmail: String) {
        logRemovedApi("SetUserEmail")
    }

    static func clearUserEmail() {
        logRemovedApi("ClearUserEmail")
    }

    static func addUserPersona(persona: String) -> Bool {
        EmbraceIO.shared.addPersona(persona, lifespan: .userSession)
        return true
    }

    static func clearUserPersona(persona: String) -> Bool {
        EmbraceIO.shared.removePersona(persona, lifespan: .userSession)
        return true
    }

    static func clearAllUserPersonas() -> Bool {
        EmbraceIO.shared.removeAllPersonas(lifespans: [.permanent, .process, .userSession])
        return true
    }

    static func addResources(_ resources: [String: String]) {
        EmbraceIO.shared.addResources(resources)
    }

    static func addSessionProperty(key: String, value: String, permanent: Bool) -> Bool {
        let lifespan: MetadataLifespan = permanent ? .permanent : .userSession
        EmbraceIO.shared.setProperty(key: key, value: value, lifespan: lifespan)
        return true
    }

    static func removeSessionProperty(key: String) -> Bool {
        EmbraceIO.shared.setProperty(key: key, value: nil, lifespan: .permanent)
        EmbraceIO.shared.setProperty(key: key, value: nil, lifespan: .userSession)
        return true
    }

    static func logMessageWithSeverityAndProperties(
        message: String,
        severity: String,
        properties: [String: String]) {
            EmbraceIO.shared.log(message,
                severity: convertStringToLogSeverity(from: severity),
                attributes: properties
            )
    }

    static func logMessageWithAttachment(
        message: String,
        severity: String,
        attributes: [String: String],
        attachment: Data) {
            EmbraceIO.shared.log(message,
                severity: convertStringToLogSeverity(from: severity),
                attachment: EmbraceLogAttachment(data: attachment),
                attributes: attributes
            )
    }

    static func logMessageWithAttachmentUrl(
        message: String,
        severity: String,
        attributes: [String: String],
        attachmentId: String,
        attachmentUrl: String) {
            if let url = URL(string: attachmentUrl) {
                EmbraceIO.shared.log(message,
                    severity: convertStringToLogSeverity(from: severity),
                    attachment: EmbraceLogAttachment(id: attachmentId, url: url),
                    attributes: attributes
                )
            } else {
                EmbraceManager.addBreadCrumb(event: "Attachment Url conversion failed for \(attachmentUrl) and \(message)")
            }
    }

    static func setUserAsPayer() -> Bool {
        EmbraceIO.shared.addPersona("payer", lifespan: .userSession)
        return true
    }

    static func clearUserAsPayer() -> Bool {
        EmbraceIO.shared.removePersona("payer", lifespan: .userSession)
        return true
    }

    static func startView(viewName: String) -> String? {
        let span = EmbraceIO.shared.createSpan(
            name: SpanSemantics.View.screenName,
            type: .view,
            attributes: [SpanSemantics.View.keyViewName: viewName]
        )

        guard let span else {
            return nil
        }

        return spanRepository.spanStarted(span: span)
    }

    static func endView(spanId: String) -> Bool {
        return stopSpan(spanId: spanId, errorCodeString: "", endTimeMs: 0.0)
    }

    static func logNetworkRequest(url: String,
                                  httpMethod: String,
                                  startInMillis: Double,
                                  endInMillis: Double,
                                  bytesSent: Double,
                                  bytesReceived: Double,
                                  statusCode: Double,
                                  error: String?) {
        var attributes: EmbraceAttributes = [
            SpanSemantics.NetworkRequest.keyMethod: httpMethod.uppercased(),
            SpanSemantics.NetworkRequest.keyUrl: url
        ]

        if statusCode >= 0 {
            attributes[SpanSemantics.NetworkRequest.keyStatusCode] = String(Int(statusCode))
        }

        if bytesSent >= 0 {
            attributes[SpanSemantics.NetworkRequest.keyBodySize] = String(Int(bytesSent))
        }

        if bytesReceived >= 0 {
            attributes[SpanSemantics.NetworkRequest.keyResponseSize] = String(Int(bytesReceived))
        }

        if let error {
            attributes[SpanSemantics.NetworkRequest.keyErrorMessage] = error
        }

        EmbraceIO.shared.createSpan(name: createNetworkSpanName(url: url, httpMethod: httpMethod),
                                    type: .networkRequest,
                                    startTime: convertDoubleToDate(ms: startInMillis),
                                    endTime: convertDoubleToDate(ms: endInMillis),
                                    attributes: attributes)
    }

    static func logNetworkClientError(url: String,
                                      httpMethod: String,
                                      startInMillis: Double,
                                      endInMillis: Double,
                                      errorType: String,
                                      errorMessage: String) {
        // createSpan has no errorCode parameter, so create the span open and end it with the code.
        let span = EmbraceIO.shared.createSpan(name: createNetworkSpanName(url: url, httpMethod: httpMethod),
                                               type: .networkRequest,
                                               startTime: convertDoubleToDate(ms: startInMillis),
                                               attributes: [
                                                   SpanSemantics.NetworkRequest.keyMethod: httpMethod.uppercased(),
                                                   SpanSemantics.NetworkRequest.keyUrl: url,
                                                   SpanSemantics.NetworkRequest.keyErrorMessage: errorMessage,
                                                   SpanSemantics.NetworkRequest.keyErrorType: errorType
                                               ])
        span?.end(errorCode: .failure, endTime: convertDoubleToDate(ms: endInMillis))
    }

    // NOTE: 6.x marked root spans (no parent id passed) as key spans via markAsKeySpan().
    // That builder step has no 7.0 equivalent and is dropped.
    static func startSpan(name: String, parentSpanId: String?, startTimeMs: Double) -> String? {
        var parent: EmbraceSpan? = nil
        if let parentSpanId, !parentSpanId.isEmpty {
            parent = spanRepository.get(spanId: parentSpanId)
        }

        let startTime = startTimeMs > 0.0 ? convertDoubleToDate(ms: startTimeMs) : Date()

        guard let span = EmbraceIO.shared.createSpan(name: name,
                                                     parentSpan: parent,
                                                     startTime: startTime) else {
            return nil
        }

        // Return the spanId
        return spanRepository.spanStarted(span: span)
    }

    static func stopSpan(spanId: String, errorCodeString: String, endTimeMs: Double) -> Bool {
        guard let span = spanRepository.get(spanId: spanId) else {
            return false
        }

        let endTime = endTimeMs > 0.0 ? convertDoubleToDate(ms: endTimeMs) : Date()
        span.end(errorCode: convertStringToErrorCode(str: errorCodeString), endTime: endTime)

        spanRepository.spanEnded(span: span)

        return true
    }

    static func addSpanEventToSpan(spanId: String, name: String, time: Double, attributes: EmbraceAttributes) -> Bool {
        guard let span = spanRepository.get(spanId: spanId) else {
            return false
        }

        // type: nil preserves 6.x behavior (events were not stamped with an emb.type).
        span.addEvent(name: name,
                      type: nil,
                      timestamp: convertDoubleToDate(ms: time),
                      attributes: attributes)

        return true
    }

    static func addSpanAttributeToSpan(spanId: String, key: String, value: String) -> Bool {
        guard let span = spanRepository.get(spanId: spanId) else {
            return false
        }

        // flush(span) was removed in 7.0; export timing is managed by the SDK.
        span.setAttribute(key: key, value: value)

        return true
    }

    static func recordCompletedSpan(
        name: String,
        startTimeMs: Double,
        endTimeMs: Double,
        errorCodeString: String,
        parentSpanId: String,
        attributes: inout [String: String],
        events: [EmbraceSpanEvent]) -> Bool {

            guard EmbraceIO.shared.state == .started else {
                return false
            }

            let parent = parentSpanId.isEmpty ? nil : spanRepository.get(spanId: parentSpanId)

            // createSpan has no errorCode parameter, so create the span open and end it with the code.
            let span = EmbraceIO.shared.createSpan(name: name,
                                                   parentSpan: parent,
                                                   type: .performance,
                                                   startTime: convertDoubleToDate(ms: startTimeMs),
                                                   events: events,
                                                   attributes: attributes)
            span?.end(errorCode: convertStringToErrorCode(str: errorCodeString),
                      endTime: convertDoubleToDate(ms: endTimeMs))
            return span != nil
    }

    static func spanExists(spanId: String) -> Bool {
        return spanRepository.get(spanId: spanId) != nil
    }

    static func logHandledException(name: String, message: String, stacktrace: String) {
        logException(name: name, message: message, stacktrace: stacktrace, handling: "handled")
    }

    static func logUnhandledException(name: String, message: String, stacktrace: String) {
        logException(name: name, message: message, stacktrace: stacktrace, handling: "unhandled")
    }

    private static func logException(name: String, message: String, stacktrace: String, handling: String) {
        let attributes: EmbraceAttributes = [
            "exception.stacktrace": stacktrace,
            "emb.exception_handling": handling,
            "exception.message": message,
            "exception.type": name
        ]

        // .exception sets emb.type = sys.exception, which 6.x set manually as an attribute.
        EmbraceIO.shared.log("Unity exception",
                             severity: .error,
                             type: .exception,
                             timestamp: Date(),
                             attributes: attributes,
                             stackTraceBehavior: .notIncluded)
    }

    static func logPushNotification(title: String, body: String, subtitle: String, badge: Int, category: String) -> Bool {

        // Borrowed from Embrace Flutter SDK
        let pushData: [AnyHashable: Any] = [
                        "aps": [
                            "alert" : [
                                "title" : title,
                                "subtitle" : subtitle,
                                "body" : body
                            ],
                            "badge" : badge,
                            "category" : category
                        ]
                    ]
        EmbraceIO.shared.addPushNotificationEvent(userInfo: pushData)
        return true
    }

    static func disable() {
        do {
            try EmbraceIO.shared.stop()
        } catch {
            os_log("Failed to stop Embrace: %{public}@", log: log, type: .error, error.localizedDescription)
        }
    }

    private static func logRemovedApi(_ name: String) {
        os_log("Embrace %{public}@ is not supported by the Embrace Apple SDK 7.x and has no effect on iOS.",
               log: log, type: .info, name)
    }

    private static func createNetworkSpanName(url: String, httpMethod: String) -> String {
        var name = "emb-" + httpMethod.uppercased()

        if let fullUrl = URL(string: url) {
            let path = fullUrl.path
            if (!path.isEmpty && path != "/") {
                name += " " + path
            }
        }

        return name
    }

    // Assumes values in Unix Epoch time
    private static func convertDoubleToDate(ms: Double) -> Date {
        return Date(timeIntervalSince1970: TimeInterval(ms / 1000.0))
    }

    private static func convertStringToErrorCode(str: String) -> EmbraceSpanErrorCode? {
        switch str {
        case "Failure": return .failure
        case "UserAbandon": return .userAbandon
        case "Unknown": return .unknown
        default: return nil
        }
    }

    private static func convertStringToLogSeverity(from inputString: String) -> EmbraceLogSeverity {
        switch inputString {
        case "info": return .info
        case "warning": return .warn
        default: return .error
        }
    }
}
