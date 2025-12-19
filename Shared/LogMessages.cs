namespace De.Amaic.Shared
{
    public static class LogMessages
    {
        public static class Info
        {
            public const string EnteringMethod = "Entering {MethodName}";
            public const string WorkerStarting = "Worker starting at: {time}";
            public const string WorkerStopping = "Worker stopping at: {time}";
        }

        public static class Error
        {
            public const string GeneralException = "An exception occurred in {MethodName}: {ExceptionMessage}";
            public const string StatusCodeFailure = "Request failed with status code {StatusCode} in {MethodName}";
            public const string DeserializingFailure = "Failed to deserialize response in {MethodName}";
        }

    }
}