namespace DS.Foundation.Automation.Contracts.TaskExecutionTrigger
{
    public class TaskExecutionConnectionContract
    {
        public long Id { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public string BaseUrl { get; set; } = "";
        public string AuthBaseUrl { get; set; } = "";
        public string AuthType { get; set; } = "";
        public string AuthKey { get; set; } = "";
        public string AuthValue { get; set; } = "";
        public string AuthUsername { get; set; } = "";
        public string AuthPassword { get; set; } = "";

    }
}
