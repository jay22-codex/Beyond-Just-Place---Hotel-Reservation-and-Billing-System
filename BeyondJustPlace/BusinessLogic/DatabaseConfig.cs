using System.Configuration;
using System.Data.SqlClient;

namespace BusinessLogic
{
    public static class DatabaseConfig
    {
        public const string DatabaseName = "BeyondJustPlaceDB";
        public const string LocalDbInstance = @"(localdb)\MSSQLLocalDB";

        private static SqlConnectionStringBuilder Build(string catalog)
        {
            var configured = ConfigurationManager.ConnectionStrings["HotelDB"];
            SqlConnectionStringBuilder builder = configured != null &&
                !string.IsNullOrWhiteSpace(configured.ConnectionString)
                ? new SqlConnectionStringBuilder(configured.ConnectionString)
                : new SqlConnectionStringBuilder
                {
                    DataSource = LocalDbInstance,
                    IntegratedSecurity = true,
                    ConnectTimeout = 30
                };
            builder.InitialCatalog = catalog;
            builder.MultipleActiveResultSets = true;
            return builder;
        }

        public static bool UsesLocalDb
        {
            get { return Build(DatabaseName).DataSource.ToLowerInvariant().Contains("(localdb)"); }
        }

        public static string MasterConnectionString
        {
            get { return Build("master").ConnectionString; }
        }

        public static string ConnectionString
        {
            get { return Build(DatabaseName).ConnectionString; }
        }
    }
}
