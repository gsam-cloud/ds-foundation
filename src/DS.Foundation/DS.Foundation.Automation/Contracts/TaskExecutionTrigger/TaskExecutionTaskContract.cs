namespace DS.Foundation.Automation.Contracts.TaskExecutionTrigger
{
    public class TaskExecutionTaskContract
    {
        public long Id { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public long ConnectionId { get; set; }
        public string RequestMethod { get; set; } = "";
        public string RequestEndpoint { get; set; } = "";
        public string RequestArguments { get; set; } = "";
        public string RequestBody { get; set; } = "";

    }
}
