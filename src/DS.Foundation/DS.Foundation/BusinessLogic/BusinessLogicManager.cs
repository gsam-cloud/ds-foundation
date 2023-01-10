using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.BusinessLogic
{
    public class BusinessLogicManager : IBusinessLogicManager
    {
        protected ILog Logger;
        protected Dictionary<string, string> paramRegistry = new Dictionary<string, string>();


        public BusinessLogicManager()
        {
            this.Logger = LogManager.GetLogger(this.GetType());
        }

        public void LoadParameters(List<KeyValuePair<string, string>> parameters)
        {
            this.paramRegistry = this.BuildParameterRegistry(parameters);
        }

        private Dictionary<string, string> BuildParameterRegistry(List<KeyValuePair<string, string>> parameters)
        {
            var registro = new Dictionary<string, string>();
            foreach (var p in parameters)
            {
                registro.Add(p.Key, p.Value);
            }
            return registro;
        }
    }
}
