using DS.Foundation.BusinessLogic;
using Microsoft.Extensions.Logging;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.NHibernate
{
    public class NHibernateBusinessLogicManager : BusinessLogicManager
    {
        protected ISession Session;
        protected String ConnectionString;

        public ITransaction BeginTransaction()
        {
            return this.Session.BeginTransaction();
        }

        public ISession GetSession() { return this.Session; }

        public NHibernateBusinessLogicManager(ISession session, ILogger logger) : base(logger)
        {
            this.Session = session;
            this.ConnectionString = this.Session.Connection.ConnectionString;

        }
    }
}
