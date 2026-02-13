using System.ComponentModel.DataAnnotations;

namespace MvcProject.Models
{
    public class StudentViewModel
    {
        public required int Id { get; set; }
      [Required]  public required string StudentName { get; set; }
      [EmailAddress]  public required string StudentEmail { get; set; }
      [Required] public required string StudentPhone { get; set; }

    }
}
