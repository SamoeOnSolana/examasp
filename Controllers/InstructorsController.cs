using App1.Models;
using Microsoft.AspNetCore.Mvc;

namespace App1.Controllers;

public class InstructorsController : Controller
{
    private static List<Instructor> _instructors = new();
    private static int _nextId = 1;

    public IActionResult Index()
    {
        return View(_instructors);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Instructor instructor)
    {
        if (!ModelState.IsValid)
        {
            return View(instructor);
        }

        instructor.Id = _nextId++;
        _instructors.Add(instructor);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var instructor = _instructors.FirstOrDefault(i => i.Id == id);
        if (instructor == null)
        {
            return NotFound();
        }
        return View(instructor);
    }

    [HttpPost]
    public IActionResult Edit(Instructor instructor)
    {
        if (!ModelState.IsValid)
        {
            return View(instructor);
        }

        var existing = _instructors.FirstOrDefault(i => i.Id == instructor.Id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.FirstName = instructor.FirstName;
        existing.LastName = instructor.LastName;
        existing.Email = instructor.Email;
        existing.Department = instructor.Department;

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var instructor = _instructors.FirstOrDefault(i => i.Id == id);
        if (instructor == null)
        {
            return NotFound();
        }
        return View(instructor);
    }

    [HttpPost]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var instructor = _instructors.FirstOrDefault(i => i.Id == id);
        if (instructor != null)
        {
            _instructors.Remove(instructor);
        }
        return RedirectToAction("Index");
    }

    public static List<Instructor> GetAllInstructors()
    {
        return _instructors;
    }
}

