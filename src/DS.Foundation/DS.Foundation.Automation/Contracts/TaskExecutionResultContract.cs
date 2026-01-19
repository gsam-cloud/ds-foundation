namespace DS.Foundation.Automation.Contracts
{
    public class TaskExecutionResultContract
    {
        public string TenantCode { get; set; } = "";
        public bool Success { get; set; }
        public string Message { get; set; } = "";

    }
}
