using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.NHibernate
{
    public class SessionWrapper
    {
        private ISession session = null;
        public SessionWrapper(ISession session)
        {
            this.session = session;
        }

        public ISession Session { get { return this.session; } }

    }
}
