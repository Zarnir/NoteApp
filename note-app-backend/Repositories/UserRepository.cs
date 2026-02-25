using System.Data;
using Dapper;
using note_app_backend.Models;

namespace note_app_backend.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnection _connection;

    public UserRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        const string sql = "SELECT * FROM Users WHERE Username = @Username";
        return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Users WHERE Id = @Id";
        return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User> CreateAsync(User user)
    {
        const string sql = @"
            INSERT INTO Users (Username, PasswordHash, CreatedAt) 
            VALUES (@Username, @PasswordHash, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        user.CreatedAt = DateTime.UtcNow;
        var id = await _connection.QuerySingleAsync<int>(sql, user);
        user.Id = id;
        return user;
    }
}
