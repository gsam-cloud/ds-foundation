
using FluentMigrator.Runner.VersionTableInfo;

namespace DS.Foundation.Data.FluentMigrator
{
    [VersionTableMetaData]
    public class CustomVersionTableMetaData : IVersionTableMetaData
    {
        public virtual string SchemaName => "";

        public virtual string TableName => "__fm_migration_history";

        public virtual string ColumnName => "version";

        public virtual string UniqueIndexName => "uq_migration_version_number";
        public virtual string AppliedOnColumnName => "applied_on";

        public virtual string DescriptionColumnName => "description";

        public virtual bool OwnsSchema => true;

        ///// <summary>
        ///// Provides access to <code>ApplicationContext</code> object.
        ///// </summary>
        ///// <remarks>
        ///// ApplicationContext value is set by FluentMigrator immediately after instantiation of a class
        ///// implementing <code>IVersionTableMetaData</code> and before any of properties of <code>IVersionTableMetaData</code>
        ///// is called. Properties can use <code>ApplicationContext</code> value to implement context-depending logic.
        ///// </remarks>
        //[Obsolete("Use dependency injection to get the IRunnerContext")]
        //public object ApplicationContext { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public bool CreateWithPrimaryKey => true;
    }
}
