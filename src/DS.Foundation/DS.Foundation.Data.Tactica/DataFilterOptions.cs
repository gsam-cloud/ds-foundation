using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica
{
    public class DataFilterOptions
    {
        public DataFilterOptions() { }
        public HashSet<string> TablesWithFilters { get; set; } = new HashSet<string>();
        public Dictionary<string, KeyValuePair<string, string>> Filters { get; set; } = new Dictionary<string, KeyValuePair<string, string>>();
        public void AddFilter(string tableName, string columnName, string value)
        {
            if (!TablesWithFilters.Contains(tableName))
            {
                TablesWithFilters.Add(tableName);
            }
            Filters[tableName] = new KeyValuePair<string, string>(columnName, value);
        }
    }
}
