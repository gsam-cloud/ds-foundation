namespace DS.Foundation.WebApi.Notification
{
    public class SlackOptions
    {
        public string WebhookUrl { get; set; } = "";
        public int MaxRetries { get; set; } = 3;
        public int RetryDelayMilliseconds { get; set; } = 1000;
    }
}
