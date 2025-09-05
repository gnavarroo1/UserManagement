using UserManagementAPI.Enums;

namespace UserManagementAPI.Configuration
{
    public class DatabaseConfiguration
    {
        public DatabaseProvider Provider { get; set; } = DatabaseProvider.SQLite;
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = "UserManagementDb";
        
        public MongoDbSettings? MongoDb { get; set; }
    }

    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string CollectionName { get; set; } = "Users";
    }
}