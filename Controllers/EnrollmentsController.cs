using App1.Models;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers;

public class EnrollmentsController : Controller
{
    private static List<Enrollment> _enrollments = new();
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult Create(int courseId)
    {
        var course = CoursesController.GetAllCourses().FirstOrDefault(c => c.Id == courseId);
        if (course == null)
        {
            return NotFound();
        }

        var students = StudentsController.GetAllStudents();
        var enrolledStudentIds = _enrollments.Where(e => e.CourseId == courseId).Select(e => e.StudentId).ToList();
        var availableStudents = students.Where(s => !enrolledStudentIds.Contains(s.Id)).ToList();

        ViewBag.Course = course;
        ViewBag.Students = availableStudents;

        var enrollment = new Enrollment { CourseId = courseId };
        return View(enrollment);
    }

    [HttpPost]
    public IActionResult Create(Enrollment enrollment)
    {
        if (!ModelState.IsValid)
        {
            var courseForView = CoursesController.GetAllCourses().FirstOrDefault(c => c.Id == enrollment.CourseId);
            var students = StudentsController.GetAllStudents();
            var enrolledStudentIds = _enrollments.Where(e => e.CourseId == enrollment.CourseId).Select(e => e.StudentId).ToList();
            var availableStudents = students.Where(s => !enrolledStudentIds.Contains(s.Id)).ToList();

            ViewBag.Course = courseForView;
            ViewBag.Students = availableStudents;
            return View(enrollment);
        }

        var student = StudentsController.GetAllStudents().FirstOrDefault(s => s.Id == enrollment.StudentId);
        var course = CoursesController.GetAllCourses().FirstOrDefault(c => c.Id == enrollment.CourseId);

        if (student == null || course == null)
        {
            return NotFound();
        }

        enrollment.Id = _nextId++;
        enrollment.Student = student;
        enrollment.Course = course;

        if (course.Enrollments == null)
        {
            course.Enrollments = new List<Enrollment>();
        }
        course.Enrollments.Add(enrollment);

        if (student.Enrollments == null)
        {
            student.Enrollments = new List<Enrollment>();
        }
        student.Enrollments.Add(enrollment);

        _enrollments.Add(enrollment);

        return RedirectToAction("Details", "Courses", new { id = enrollment.CourseId });
    }
}

