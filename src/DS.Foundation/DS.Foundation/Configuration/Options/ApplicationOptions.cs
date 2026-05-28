using DS.Foundation.Configuration.Options.DataIntegration;
using System.Collections.Generic;

namespace DS.Foundation.Configuration.Options
{
    public class ApplicationOptions
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public List<SettingOptions> Settings { get; set; } = new List<SettingOptions>();
        public DataStoreOptions DataStore { get; set; } = new DataStoreOptions();
    }
}
