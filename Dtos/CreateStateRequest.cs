using System.ComponentModel.DataAnnotations;

namespace MvcProject.Dtos
{
    public class CreateStateRequest
    {
     [Required]   public required string Name { get; set; }

     [Required] 
     [StringLength(2,MinimumLength =2)] public required string Code { get; set; }
    }
}
