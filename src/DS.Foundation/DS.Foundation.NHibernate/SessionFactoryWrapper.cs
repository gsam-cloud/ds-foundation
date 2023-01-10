using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.NHibernate
{
    public class SessionFactoryWrapper
    {
        private ISessionFactory sessionFactory = null;
        public SessionFactoryWrapper(ISessionFactory sessionFactory)
        {
            this.sessionFactory = sessionFactory;
        }

        public ISessionFactory SessionFactory { get { return this.sessionFactory; } }
    }
}
