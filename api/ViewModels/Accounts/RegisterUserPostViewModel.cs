using System.ComponentModel.DataAnnotations;

namespace api.ViewModels.Accounts;

public class RegisterUserPostViewModel
{
    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }
    public required string Password { get; set; }
}
