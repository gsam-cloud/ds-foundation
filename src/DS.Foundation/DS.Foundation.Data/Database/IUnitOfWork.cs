using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database
{
    public interface IUnitOfWork
    {
        void Execute(string v);
    }
}
