using Microsoft.AspNetCore.Mvc;
using CampusMvc.Models;
using CampusMvc.Services;
using CampusMvc.ViewModels;

namespace CampusMvc.Controllers;

// Slides 19 & 25: Controller connects data to views and handles GET/POST
public class StudentsController : Controller
{
    private readonly IStudentStore _store;

    public StudentsController(IStudentStore store)
        => _store = store;

    public IActionResult Index()
        => View(_store.GetAll());

    public IActionResult Details(int id)
    {
        var student = _store.Find(id);
        if (student is null) return NotFound();
        return View(student);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentCreateVm input)
    {
        if (!ModelState.IsValid) return View(input);

        _store.Add(new Student
        {
            Name = input.Name,
            Email = input.Email
            // TODO (Slide 30 Activity): Map Course = input.Course
        });

        return RedirectToAction(nameof(Index));
    }
}
