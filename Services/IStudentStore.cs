using CampusMvc.Models;

namespace CampusMvc.Services;

// Slide 13: Give the controller a data service
public interface IStudentStore
{
    IReadOnlyList<Student> GetAll();
    Student? Find(int id);
    void Add(Student student);
}
