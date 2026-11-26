using CampusNotesHub.Models;

namespace CampusNotesHub.Interfaces;

public interface INoteRepository
{
    Task<List<LectureNote>> GetAllAsync();
    Task AddAsync(LectureNote note);
    Task<List<LectureNote>> SearchBySubjectAsync(string subjectCode);
    Task<bool> DeleteAsync(int id);
}