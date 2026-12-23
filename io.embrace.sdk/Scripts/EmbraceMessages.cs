namespace EmbraceSDK
{
    public static class EmbraceMessages
    {
        public const string DEFAULT_LOG_MESSAGE = "Embrace SDK Log Message";
        public const string ANDROID_SDK_INITIALIZED = "Embrace Unity SDK initializing java objects";
        public const string IOS_SDK_INITIALIZED = "initializing Objc objects";
        public const string LAST_RUN_STATE_ERROR = "Unable to get last run end state, Embrace SDK not initialized";
        public const string SET_USER_IDENTIFIER_ERROR = "Unable to set user identifier, Embrace SDK not initialized";
        public const string CLEAR_USER_IDENTIFIER_ERROR = "Unable to clear user identifier, Embrace SDK not initialized";
        public const string SET_USERNAME_ERROR = "Unable to set username, Embrace SDK not initialized";
        public const string CLEAR_USERNAME_ERROR = "Unable to clear username, Embrace SDK not initialized";
        public const string SET_USER_EMAIL_ERROR = "Unable to set user email, Embrace SDK not initialized";
        public const string CLEAR_USER_EMAIL_ERROR = "Unable to clear user email, Embrace SDK not initialized";
        public const string ADD_USER_PERSONA_ERROR = "Unable to add user persona, Embrace SDK not initialized";
        public const string CLEAR_USER_PERSONA_ERROR = "Unable to clear user persona, Embrace SDK not initialized";
        public const string CLEAR_ALL_USER_PERSONAS_ERROR = "Unable to clear all user personas, Embrace SDK not initialized";
        public const string ADD_SESSION_PROPERTY_ERROR = "Unable to add session property, Embrace SDK not initialized";
        public const string REMOVE_SESSION_PROPERTY_ERROR = "Unable to remove session property, Embrace SDK not initialized";
        public const string GET_SESSION_PROPERTIES_ERROR = "Unable to get session properties, Embrace SDK not initialized";
        public const string LOG_MESSAGE_ERROR = "Unable to log message, Embrace SDK not initialized";
        public const string ADD_BREADCRUMB_ERROR = "Unable to add breadcrumb, Embrace SDK not initialized";
        public const string END_SESSION_ERROR = "Unable to end session, Embrace SDK not initialized";
        public const string GET_DEVICE_ID_ERROR = "Unable to get device id, Embrace SDK not initialized";
        public const string START_VIEW_ERROR = "Unable to start view, Embrace SDK not initialized";
        public const string END_VIEW_ERROR = "Unable to end view, Embrace SDK not initialized";
        public const string SET_METADATA_ERROR = "Unable to set metadata, Embrace SDK not initialized";
        public const string RECORD_COMPLETED_NETWORK_REQUEST_ERROR = "Unable to record completed network request, Embrace SDK not initialized";
        public const string RECORD_INCOMPLETE_NETWORK_REQUEST_ERROR = "Unable to record incomplete network request, Embrace SDK not initialized";
        public const string LOG_UNHANDLED_UNITY_EXCEPTION_ERROR = "Unable to log unhandled Unity exception, Embrace SDK not initialized";
        public const string LOG_HANDLED_UNITY_EXCEPTION_ERROR = "Unable to log handled Unity exception, Embrace SDK not initialized";
        public const string GET_CURRENT_SESSION_ID_ERROR = "Unable to get current session id, Embrace SDK not initialized";
        public const string RECORD_PUSH_NOTIFICATION_ERROR = "Unable to record push notification, Embrace SDK not initialized";
        public const string SPAN_EXISTS_ERROR = "Unable to check if span exists, Embrace SDK not initialized";
        public const string START_SPAN_ERROR = "Unable to start span, Embrace SDK not initialized";
        public const string STOP_SPAN_ERROR = "Unable to stop span, Embrace SDK not initialized";
        public const string ADD_SPAN_EVENT_ERROR = "Unable to add span event, Embrace SDK not initialized";
        public const string ADD_SPAN_ATTRIBUTE_ERROR = "Unable to add span attribute, Embrace SDK not initialized";
        public const string RECORD_COMPLETED_SPAN_ERROR = "Unable to record completed span, Embrace SDK not initialized";
        public const string IS_NETWORK_SPAN_FORWARDING_ENABLED_ERROR = "Unable to check if network span forwarding is enabled, Embrace SDK not initialized";
        public const string STARTUP_ARGS_ERROR = "Embrace iOS support requires the use of EmbraceStartupArgs";
        public const string STARTUP_NATIVE_START_FAILED_ERROR = "Embrace iOS SDK failed to start. Check that the App ID passed in EmbraceStartupArgs is correct.";
        public const string STARTUP_READINESS_TIMEOUT_WARNING = "Embrace SDK: timed out waiting for the native SDK to become ready for calls. Continuing anyway; some early calls made during startup may have been dropped.";
        public const string STARTUP_READINESS_SLOW_WAIT_LOG = "Embrace SDK: still waiting for the native SDK to become ready for calls after {0}ms.";
        public const string SET_USER_AS_PAYER_ERROR = "Unable to set user as payer, Embrace SDK not initialized";
        public const string CLEAR_USER_AS_PAYER_ERROR = "Unable to clear user as payer, Embrace SDK not initialized";
        public const string GET_SESSION_PROPERTIES_DEPRECATED = "GetSessionProperties is deprecated.";
        public const string STRING_CONVERSION_ERROR = "Unable to convert string to message severity";
        public const string STUB_INITIALIZE_SDK = "InitializeSDK";
        public const string STUB_START_SDK = "StartSDK";
        public const string STUB_GET_LAST_RUN_END_STATE = "GetLastRunEndState";
        public const string STUB_CLEAR_USER_IDENTIFIER = "ClearUserIdentifier";
        public const string STUB_CLEAR_USERNAME = "ClearUsername";
        public const string STUB_CLEAR_USER_EMAIL = "ClearUserEmail";
        public const string STUB_SET_USER_AS_PAYER = "SetUserAsPayer";
        public const string STUB_CLEAR_USER_AS_PAYER = "ClearUserAsPayer";
        public const string STUB_CLEAR_ALL_USER_PERSONAS = "ClearAllUserPersonas";
        public const string STUB_GET_SESSION_PROPERTIES = "GetSessionProperties";
        public const string STUB_END_SESSION = "EndSession";
        public const string STUB_GET_DEVICE_ID = "GetDeviceId";
        public const string STUB_GET_CURRENT_SESSION_ID = "GetCurrentSessionId";
    }
}