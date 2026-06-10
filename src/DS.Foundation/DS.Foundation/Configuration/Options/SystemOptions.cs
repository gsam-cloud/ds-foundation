using System.Collections.Generic;

namespace DS.Foundation.Configuration.Options
{
    public class SystemOptions
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public string Environment { get; set; } = "DEFAULT";
        public SchedulerOptions Scheduler { get; set; } = new SchedulerOptions();
        public ApplicationOptions Application { get; set; } = new ApplicationOptions();
        public Dictionary<string, ServiceOptions> Services { get; set; } = new Dictionary<string, ServiceOptions>();
        public string CookieName { get { return this.Code + "-USR-SID"; } }
    }
}
