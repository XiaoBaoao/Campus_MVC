using System.Collections.Generic;
using System.Linq;
using CampusMvc.Models;

namespace CampusMvc.Services;

// Slides 14-17: DemoStudentStore keeps students in memory
public class DemoStudentStore : IStudentStore
{
    private readonly object _gate = new();
    private int _nextId = 2;
    private readonly List<Student> _students = new()
    {
        new Student
        {
            Id = 1,
            Name = "Ana Cruz",
            Email = "ana@example.com"
            // TODO (Slide 30 Activity): Optional seed value for Course
        }
    };

    public IReadOnlyList<Student> GetAll()
    {
        lock (_gate)
            return _students.Select(Copy).ToList();
    }

    public Student? Find(int id)
    {
        lock (_gate)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            return student is null ? null : Copy(student);
        }
    }

    public void Add(Student student)
    {
        lock (_gate)
        {
            var saved = Copy(student);
            saved.Id = _nextId++;
            _students.Add(saved);
            student.Id = saved.Id;
        }
    }

    // Slide 17 Note: "If you add Course later, include it here too."
    private static Student Copy(Student student)
        => new Student
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email
            // TODO (Slide 30 Activity): Copy Course = student.Course
        };
}
