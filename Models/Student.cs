using System.ComponentModel.DataAnnotations;

namespace App1.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = "";

    [Required]
    public string LastName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    public List<Enrollment> Enrollments { get; set; } = new();
}

