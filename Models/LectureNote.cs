namespace CampusNotesHub.Models;

public class LectureNote 
{ 
    public int Id { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ResourceLink { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.Now;
}