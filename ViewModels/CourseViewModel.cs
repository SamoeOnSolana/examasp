namespace App1.ViewModels;

public class CourseViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int Credits { get; set; }
    public string? InstructorName { get; set; }
    public int StudentsCount { get; set; }
}

