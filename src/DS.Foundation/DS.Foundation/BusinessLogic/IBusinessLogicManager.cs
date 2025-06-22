using System.Collections.Generic;

namespace DS.Foundation.BusinessLogic
{
    public interface IBusinessLogicManager
    {
        void LoadParameters(List<KeyValuePair<string, string>> parameters);
    }
}