using App1.Models;
using App1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers;

public class StudentsController : Controller
{
    private static List<Student> _students = new();
    private static int _nextId = 1;

    public IActionResult Index(string? searchName, string? searchEmail)
    {
        var students = _students.AsQueryable();

        if (!string.IsNullOrEmpty(searchName))
        {
            students = students.Where(s => s.FirstName.Contains(searchName, StringComparison.OrdinalIgnoreCase) ||
                                          s.LastName.Contains(searchName, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(searchEmail))
        {
            students = students.Where(s => s.Email.Contains(searchEmail, StringComparison.OrdinalIgnoreCase));
        }

        var viewModels = students.Select(s => new StudentViewModel
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Email = s.Email,
            DateOfBirth = s.DateOfBirth
        }).ToList();

        ViewBag.SearchName = searchName;
        ViewBag.SearchEmail = searchEmail;

        return View(viewModels);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        student.Id = _nextId++;
        _students.Add(student);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    [HttpPost]
    public IActionResult Edit(Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        var existing = _students.FirstOrDefault(s => s.Id == student.Id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.FirstName = student.FirstName;
        existing.LastName = student.LastName;
        existing.Email = student.Email;
        existing.DateOfBirth = student.DateOfBirth;

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    [HttpPost]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            _students.Remove(student);
        }
        return RedirectToAction("Index");
    }

    public static List<Student> GetAllStudents()
    {
        return _students;
    }
}

