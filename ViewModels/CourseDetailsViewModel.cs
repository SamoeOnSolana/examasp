namespace App1.ViewModels;

public class CourseDetailsViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int Credits { get; set; }
    public string? InstructorName { get; set; }
    public List<StudentViewModel> Students { get; set; } = new();
}

