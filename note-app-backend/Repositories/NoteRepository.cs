using System.Data;
using Dapper;
using note_app_backend.Models;

namespace note_app_backend.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly IDbConnection _connection;

    public NoteRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<IEnumerable<Note>> GetByUserIdAsync(int userId, string? searchTerm = null)
    {
        var sql = "SELECT * FROM Notes WHERE UserId = @UserId";
        
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            sql += " AND Title LIKE @SearchTerm";
            return await _connection.QueryAsync<Note>(
                sql + " ORDER BY CreatedAt DESC", 
                new { UserId = userId, SearchTerm = $"%{searchTerm}%" });
        }

        return await _connection.QueryAsync<Note>(
            sql + " ORDER BY CreatedAt DESC", 
            new { UserId = userId });
    }

    public async Task<Note?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Notes WHERE Id = @Id";
        return await _connection.QueryFirstOrDefaultAsync<Note>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(int userId, string title, string? content)
    {
        const string sql = @"
            INSERT INTO Notes (UserId, Title, Content, CreatedAt, UpdatedAt) 
            VALUES (@UserId, @Title, @Content, @CreatedAt, @UpdatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        var now = DateTime.UtcNow;
        var id = await _connection.QuerySingleAsync<int>(sql, new
        {
            UserId = userId,
            Title = title,
            Content = content,
            CreatedAt = now,
            UpdatedAt = now
        });

        return id;
    }

    public async Task<bool> UpdateAsync(int id, int userId, string title, string? content)
    {
        const string sql = @"
            UPDATE Notes 
            SET Title = @Title, Content = @Content, UpdatedAt = @UpdatedAt 
            WHERE Id = @Id AND UserId = @UserId";
        
        var rowsAffected = await _connection.ExecuteAsync(sql, new
        {
            Id = id,
            UserId = userId,
            Title = title,
            Content = content,
            UpdatedAt = DateTime.UtcNow
        });

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        const string sql = "DELETE FROM Notes WHERE Id = @Id AND UserId = @UserId";
        var rowsAffected = await _connection.ExecuteAsync(sql, new { Id = id, UserId = userId });
        return rowsAffected > 0;
    }
}
