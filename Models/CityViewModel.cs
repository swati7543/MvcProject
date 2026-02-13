using MvcProject.Data;

namespace MvcProject.Models
{
    public class CityViewModel
    {
        public int Id { get; set; }
        public required string CityName { get; set; }
        public required int StateId { get; set; }
        public required string StateName { get; set; }
    }
}
