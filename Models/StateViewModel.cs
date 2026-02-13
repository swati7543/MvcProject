using System.ComponentModel.DataAnnotations;

namespace MvcProject.Models
{
    public class StateViewModel
    {
        public required int Id { get; init; }

        [Required] 
        public required string StateName { get; init; }

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public required string Code { get; init; }
    }
}
