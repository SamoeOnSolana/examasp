using System.ComponentModel.DataAnnotations;

namespace App1.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    [Required]
    [Range(1, 10)]
    public int Credits { get; set; }

    public int? InstructorId { get; set; }
    public Instructor? Instructor { get; set; }

    public List<Enrollment> Enrollments { get; set; } = new();
}

