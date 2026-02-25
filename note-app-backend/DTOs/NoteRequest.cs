namespace note_app_backend.DTOs;

public class NoteRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
}
