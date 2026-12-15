// swift-tools-version: 5.7
// The swift-tools-version declares the minimum version of Swift required to build this package.

import PackageDescription

let package = Package(
    name: "EmbraceUnityiOS",
    platforms: [
        .iOS(.v15), .tvOS(.v15), .macOS(.v13), .watchOS(.v9)
    ],
    products: [
        .library(name: "EmbraceUnityiOS", targets: ["EmbraceUnityiOS"]),
    ],
    dependencies: [
        .package(url: "https://github.com/embrace-io/embrace-apple-sdk.git", exact: "7.2.0"),
        // embrace-apple-sdk 7.2.0 declares from: "2.1.1" but requires APIs added in 2.3.0
        .package(url: "https://github.com/open-telemetry/opentelemetry-swift-core", from: "2.3.0")
    ],
    targets: [
        .target(
            name: "EmbraceUnityiOS",
            dependencies: [
                .product(name: "EmbraceCore", package: "embrace-apple-sdk"),
                .product(name: "EmbraceIO", package: "embrace-apple-sdk"),
                .product(name: "EmbraceSemantics", package: "embrace-apple-sdk"),
                .product(name: "OpenTelemetryApi", package: "opentelemetry-swift-core")
            ]
        )
    ]
)
