using note_app_backend.Models;

namespace note_app_backend.Repositories;

public interface INoteRepository
{
    Task<IEnumerable<Note>> GetByUserIdAsync(int userId, string? searchTerm = null);
    Task<Note?> GetByIdAsync(int id);
    Task<int> CreateAsync(int userId, string title, string? content);
    Task<bool> UpdateAsync(int id, int userId, string title, string? content);
    Task<bool> DeleteAsync(int id, int userId);
}
