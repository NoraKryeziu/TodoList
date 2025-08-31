using System.ComponentModel.DataAnnotations;

namespace api.ViewModels.Todo;

public class TodoUpdateViewModel
{
    [Required]
    [MaxLength(30, ErrorMessage = "Titel får endast vara 30 tecken")]
    public required string Title { get; set; }
    public bool IsCompleted { get; set; }
}
