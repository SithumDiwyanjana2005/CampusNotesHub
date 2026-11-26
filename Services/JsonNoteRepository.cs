using System.Text.Json;
using CampusNotesHub.Interfaces;
using CampusNotesHub.Models;

namespace CampusNotesHub.Services;

public class JsonNoteRepository : INoteRepository
{
    private readonly string _filePath = "notes.json";
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public async Task<List<LectureNote>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new List<LectureNote>();
        }

        string json = await File.ReadAllTextAsync(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<LectureNote>();
        }

        return JsonSerializer.Deserialize<List<LectureNote>>(json) ?? new List<LectureNote>();
    }

    public async Task AddAsync(LectureNote note)
    {
        var notes = await GetAllAsync();

        // අලුත් Id එකක් auto generate කරනවා (LINQ)
        note.Id = notes.Any() ? notes.Max(n => n.Id) + 1 : 1;
        notes.Add(note);

        await SaveToFileAsync(notes);
    }

    public async Task<List<LectureNote>> SearchBySubjectAsync(string subjectCode)
    {
        var notes = await GetAllAsync();

        // LINQ පාවිච්චි කරලා SubjectCode එකෙන් filter කරනවා
        return notes
            .Where(n => n.SubjectCode.Contains(subjectCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var notes = await GetAllAsync();
        var noteToRemove = notes.FirstOrDefault(n => n.Id == id);

        if (noteToRemove == null)
        {
            return false;
        }

        notes.Remove(noteToRemove);
        await SaveToFileAsync(notes);
        return true;
    }

    private async Task SaveToFileAsync(List<LectureNote> notes)
    {
        string json = JsonSerializer.Serialize(notes, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }
}