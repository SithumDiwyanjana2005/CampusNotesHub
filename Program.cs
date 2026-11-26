using CampusNotesHub.Interfaces;
using CampusNotesHub.Models;
using CampusNotesHub.Services;

INoteRepository repository = new JsonNoteRepository();

while (true)
{
    Console.WriteLine("\n=== Campus Lecture Notes Hub ===");
    Console.WriteLine("1. Add a new note");
    Console.WriteLine("2. View all notes");
    Console.WriteLine("3. Search notes by subject");
    Console.WriteLine("4. Delete a note");
    Console.WriteLine("5. Exit");
    Console.Write("Select an option (1-5): ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Subject Code (e.g., TICT1233): ");
            string subject = Console.ReadLine() ?? "";

            Console.Write("Title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Resource Link / Path: ");
            string link = Console.ReadLine() ?? "";

            var newNote = new LectureNote
            {
                SubjectCode = subject,
                Title = title,
                ResourceLink = link
            };

            await repository.AddAsync(newNote);
            Console.WriteLine("Note added successfully!");
            break;

        case "2":
            var allNotes = await repository.GetAllAsync();
            if (!allNotes.Any())
            {
                Console.WriteLine("No notes found.");
            }
            else
            {
                foreach (var n in allNotes)
                {
                    Console.WriteLine($"[{n.Id}] {n.SubjectCode} - {n.Title} | Link: {n.ResourceLink} ({n.UploadedAt:yyyy-MM-dd})");
                }
            }
            break;

        case "3":
            Console.Write("Enter Subject Code to search: ");
            string searchCode = Console.ReadLine() ?? "";
            var results = await repository.SearchBySubjectAsync(searchCode);

            if (!results.Any())
            {
                Console.WriteLine("No matching notes found.");
            }
            else
            {
                foreach (var n in results)
                {
                    Console.WriteLine($"[{n.Id}] {n.SubjectCode} - {n.Title} | Link: {n.ResourceLink}");
                }
            }
            break;

        case "4":
            Console.Write("Enter Note ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int idToDelete))
            {
                bool deleted = await repository.DeleteAsync(idToDelete);
                Console.WriteLine(deleted ? "Note deleted!" : "Note ID not found.");
            }
            else
            {
                Console.WriteLine("Invalid ID format.");
            }
            break;

        case "5":
            Console.WriteLine("Goodbye!");
            return;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}