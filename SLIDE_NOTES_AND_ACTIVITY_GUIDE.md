# CampusMvc — Lecture Walkthrough & Slide 30 Activity Guide

## How to Run (Slide 08)
```bash
dotnet --list-sdks
dotnet run
```
Then open `http://localhost:5080/Students` in your browser.

---

## Slide-by-Slide Implementation Map (Slides 08–25)
- **Slide 08–09 (`CampusMvc/`):** Project structure separating `Controllers`, `Models`, `ViewModels`, `Services`, and `Views`.
- **Slide 10–11 (`Program.cs`):** Registers `AddControllersWithViews()` and maps `{controller=Students}/{action=Index}/{id?}`.
- **Slide 12 (`Models/Student.cs`):** Domain/display model representing a student record (`Id`, `Name`, `Email`).
- **Slide 13–18 (`Services/IStudentStore.cs`, `DemoStudentStore.cs`):** Thread-safe in-memory singleton store seeded with `"Ana Cruz"` (`Id = 1`).
  - *Crucial Slide 17 Warning:* `DemoStudentStore.Copy(Student)` clones objects on read/write. **"If you add Course later, include it here too."**
- **Slide 19–21 (`Controllers/StudentsController.cs`, `Views/Students/Index.cshtml`, `Details.cshtml`):** Constructor injection of `IStudentStore`, returning `View(model)` or `NotFound()` (HTTP 404).
- **Slide 22–26 (`ViewModels/StudentCreateVm.cs`, `Views/Students/Create.cshtml`, `StudentsController.Create`):** Separates form input (`StudentCreateVm`) from the stored entity (`Student`), validates via DataAnnotations + `ModelState.IsValid`, and follows the Post-Redirect-Get (PRG) pattern.

---

## Slide 30: Class Activity — Add a `Course` Field

### 1. Build (Files to Update)
1. **`ViewModels/StudentCreateVm.cs`** (Input model + Required validation):
   ```csharp
   [Required]
   public string Course { get; set; } = "";
   ```
2. **`Models/Student.cs`** (Display/domain model):
   ```csharp
   public string Course { get; set; } = "";
   ```
3. **`Views/Students/Create.cshtml`** (Form inputs + Tag Helpers):
   ```html
   <label asp-for="Course"></label>
   <input asp-for="Course" />
   <span asp-validation-for="Course"></span>
   ```
4. **`Controllers/StudentsController.cs`** (Mapping inside `[HttpPost] Create`):
   ```csharp
   _store.Add(new Student {
       Name = input.Name,
       Email = input.Email,
       Course = input.Course
   });
   ```
5. **`Services/DemoStudentStore.cs`** (Don't miss Slide 17's note!):
   Update `Copy(Student student)` so `Course = student.Course` is copied when saving and retrieving!
6. **`Views/Students/Details.cshtml`** (Display on details page):
   ```html
   <p><strong>Course:</strong> @Model.Course</p>
   ```

### 2. Verify
- **Submit an empty Course:** Returns `Create` view with validation error (`The Course field is required.`).
- **Submit a valid Course:** Saves and redirects (`302`) to `/Students`.
- **Display on details page:** Click the new student link to verify `/Students/Details/{id}` renders the Course.

### 3. Explain (Discussion Answers)
- **Which files changed?** `StudentCreateVm.cs`, `Student.cs`, `Create.cshtml`, `StudentsController.cs`, `DemoStudentStore.cs` (`Copy` method), and `Details.cshtml`.
- **Where is input validated?** In ASP.NET Core MVC model validation on the server when `StudentCreateVm` is bound and checked via `ModelState.IsValid` using the `[Required]` attribute (and optionally client-side if jQuery validation scripts are enabled).
- **Why is validation still needed on the server?** Browser/client-side checks can be bypassed easily (e.g., via `curl`, Postman, browser DevTools, or disabled JavaScript). Server-side validation is the security and data-integrity boundary.
