using System.ComponentModel.DataAnnotations;

namespace CampusMvc.ViewModels;

// Slide 23: Use a dedicated form input model
public class StudentCreateVm
{
    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    // TODO (Slide 30 Activity): Add [Required] Course property here
}
