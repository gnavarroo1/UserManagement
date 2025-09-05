using MongoDB.Driver;
using UserManagementAPI.Configuration;
using UserManagementAPI.Models;
using Microsoft.Extensions.Options;

namespace UserManagementAPI.Services.Providers
{
    public class MongoDbDatabaseService : IDatabaseService
    {
        private readonly IMongoCollection<MongoUser> _usersCollection;
        private readonly ILogger<MongoDbDatabaseService> _logger;
        private static int _nextUserId = 1;

        public MongoDbDatabaseService(IOptions<DatabaseConfiguration> config, ILogger<MongoDbDatabaseService> logger)
        {
            _logger = logger;
            
            if (config.Value.MongoDb == null)
                throw new ArgumentException("MongoDB configuration is required");
                
            var client = new MongoClient(config.Value.MongoDb.ConnectionString);
            var database = client.GetDatabase(config.Value.MongoDb.DatabaseName);
            _usersCollection = database.GetCollection<MongoUser>(config.Value.MongoDb.CollectionName);
        }

        public async Task<IEnumerable<User>> GetUsersAsync(int page, int pageSize)
        {
            _logger.LogInformation("Retrieving users from MongoDB - Page: {Page}, PageSize: {PageSize}", page, pageSize);
            
            var mongoUsers = await _usersCollection
                .Find(_ => true)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();
                
            return mongoUsers.Select(mu => mu.ToUser());
        }

        public async Task<int> GetUserCountAsync()
        {
            return (int)await _usersCollection.CountDocumentsAsync(_ => true);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            _logger.LogInformation("Retrieving user from MongoDB with ID: {UserId}", id);
            
            var mongoUser = await _usersCollection
                .Find(u => u.UserId == id)
                .FirstOrDefaultAsync();
                
            return mongoUser?.ToUser();
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var mongoUser = await _usersCollection
                .Find(u => u.Email == email)
                .FirstOrDefaultAsync();
                
            return mongoUser?.ToUser();
        }

        public async Task<User> CreateUserAsync(User user)
        {
            _logger.LogInformation("Creating user in MongoDB: {Email}", user.Email);
            
            user.Id = _nextUserId++;
            user.CreatedAt = DateTime.UtcNow;
            
            var mongoUser = MongoUser.FromUser(user);
            await _usersCollection.InsertOneAsync(mongoUser);
            
            return user;
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            _logger.LogInformation("Updating user in MongoDB: {UserId}", user.Id);
            
            user.UpdatedAt = DateTime.UtcNow;
            var mongoUser = MongoUser.FromUser(user);
            
            await _usersCollection.ReplaceOneAsync(
                u => u.UserId == user.Id, 
                mongoUser);
                
            return user;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            _logger.LogInformation("Deleting user from MongoDB: {UserId}", id);
            
            var result = await _usersCollection.DeleteOneAsync(u => u.UserId == id);
            return result.DeletedCount > 0;
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            var count = await _usersCollection.CountDocumentsAsync(u => u.UserId == id);
            return count > 0;
        }
    }
}