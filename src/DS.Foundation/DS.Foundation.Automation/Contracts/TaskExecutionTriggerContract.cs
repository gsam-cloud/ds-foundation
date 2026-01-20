using DS.Foundation.Automation.Contracts.TaskExecutionTrigger;
using System.Collections.Generic;

namespace DS.Foundation.Automation.Contracts
{
    public class TaskExecutionTriggerContract
    {
        public string TenantCode { get; set; } = "";
        public List<string> TasksCodes { get; set; } = new List<string>();
        public List<TaskExecutionConnectionContract> Connections { get; set; }
            = new List<TaskExecutionConnectionContract>();

        public List<TaskExecutionTaskContract> Tasks { get; set; }
            = new List<TaskExecutionTaskContract>();

    }
}
