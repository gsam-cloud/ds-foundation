
using FluentMigrator.Runner.VersionTableInfo;

namespace DS.Foundation.Data.FluentMigrator
{
    [VersionTableMetaData]
    public class CustomVersionTableMetaData : IVersionTableMetaData
    {
        public virtual string SchemaName => "";
        public virtual bool OwnsSchema => true;
        public virtual string TableName => "__fm_migration_history";
        public virtual string ColumnName => "version";
        public bool CreateWithPrimaryKey => false; //Debe ser false para que funcione con PostgreSQL
        public virtual string UniqueIndexName => "uq_migration_version_number";
        public virtual string AppliedOnColumnName => "applied_on";
        public virtual string DescriptionColumnName => "description";


    }
}
