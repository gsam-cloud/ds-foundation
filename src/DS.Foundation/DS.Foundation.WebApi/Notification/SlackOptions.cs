namespace DS.Foundation.WebApi.Notification
{
    public class SlackOptions
    {
        public string WebhookUrl { get; set; } = "";
        public int MaxRetries { get; set; } = 3;
        public int RetryDelayMilliseconds { get; set; } = 1000;

        /// <summary>
        /// Maximum time for each attempt, in seconds. Defaults to 10.
        /// A message takes at most <c>MaxRetries × TimeoutSeconds</c> plus the delays between retries.
        /// </summary>
        public int TimeoutSeconds { get; set; } = 10;
    }
}
