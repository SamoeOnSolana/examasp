using App1.Models;
using App1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers;

public class CoursesController : Controller
{
    private static List<Course> _courses = new();
    private static int _nextId = 1;

    public IActionResult Index(int? instructorId, int? minStudents)
    {
        var courses = _courses.AsQueryable();

        if (instructorId.HasValue)
        {
            courses = courses.Where(c => c.InstructorId == instructorId.Value);
        }

        if (minStudents.HasValue)
        {
            courses = courses.Where(c => c.Enrollments.Count >= minStudents.Value);
        }

        var viewModels = courses.Select(c => new CourseViewModel
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Credits = c.Credits,
            InstructorName = c.Instructor != null ? $"{c.Instructor.FirstName} {c.Instructor.LastName}" : null,
            StudentsCount = c.Enrollments.Count
        }).ToList();

        ViewBag.Instructors = InstructorsController.GetAllInstructors();
        ViewBag.InstructorId = instructorId;
        ViewBag.MinStudents = minStudents;

        return View(viewModels);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        var viewModel = new CourseDetailsViewModel
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Credits = course.Credits,
            InstructorName = course.Instructor != null ? $"{course.Instructor.FirstName} {course.Instructor.LastName}" : null,
            Students = course.Enrollments.Select(e => new StudentViewModel
            {
                Id = e.Student!.Id,
                FirstName = e.Student.FirstName,
                LastName = e.Student.LastName,
                Email = e.Student.Email,
                DateOfBirth = e.Student.DateOfBirth,
                Grade = e.Grade
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Instructors = InstructorsController.GetAllInstructors();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Course course)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Instructors = InstructorsController.GetAllInstructors();
            return View(course);
        }

        if (course.InstructorId.HasValue)
        {
            var instructor = InstructorsController.GetAllInstructors().FirstOrDefault(i => i.Id == course.InstructorId.Value);
            course.Instructor = instructor;
        }

        course.Id = _nextId++;
        _courses.Add(course);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }
        ViewBag.Instructors = InstructorsController.GetAllInstructors();
        return View(course);
    }

    [HttpPost]
    public IActionResult Edit(Course course)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Instructors = InstructorsController.GetAllInstructors();
            return View(course);
        }

        var existing = _courses.FirstOrDefault(c => c.Id == course.Id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Title = course.Title;
        existing.Description = course.Description;
        existing.Credits = course.Credits;
        existing.InstructorId = course.InstructorId;

        if (course.InstructorId.HasValue)
        {
            var instructor = InstructorsController.GetAllInstructors().FirstOrDefault(i => i.Id == course.InstructorId.Value);
            existing.Instructor = instructor;
        }
        else
        {
            existing.Instructor = null;
        }

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }
        return View(course);
    }

    [HttpPost]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);
        if (course != null)
        {
            _courses.Remove(course);
        }
        return RedirectToAction("Index");
    }

    public static List<Course> GetAllCourses()
    {
        return _courses;
    }
}

