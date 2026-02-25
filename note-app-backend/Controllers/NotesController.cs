using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using note_app_backend.DTOs;
using note_app_backend.Repositories;

namespace note_app_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly INoteRepository _noteRepository;

    public NotesController(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return int.Parse(userIdClaim!.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetNotes([FromQuery] string? search)
    {
        var userId = GetUserId();
        var notes = await _noteRepository.GetByUserIdAsync(userId, search);
        return Ok(notes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetNote(int id)
    {
        var note = await _noteRepository.GetByIdAsync(id);
        if (note == null)
        {
            return NotFound();
        }

        var userId = GetUserId();
        if (note.UserId != userId)
        {
            return Forbid();
        }

        return Ok(note);
    }

    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] NoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Title is required" });
        }

        var userId = GetUserId();
        var noteId = await _noteRepository.CreateAsync(userId, request.Title, request.Content);
        var note = await _noteRepository.GetByIdAsync(noteId);
        
        return CreatedAtAction(nameof(GetNote), new { id = noteId }, note);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateNote(int id, [FromBody] NoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Title is required" });
        }

        var userId = GetUserId();
        var success = await _noteRepository.UpdateAsync(id, userId, request.Title, request.Content);
        
        if (!success)
        {
            return NotFound();
        }

        var note = await _noteRepository.GetByIdAsync(id);
        return Ok(note);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var userId = GetUserId();
        var success = await _noteRepository.DeleteAsync(id, userId);
        
        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}
