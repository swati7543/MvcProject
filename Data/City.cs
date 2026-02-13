using System.ComponentModel.DataAnnotations.Schema;

namespace MvcProject.Data
{
    public class City
    {
        public int Id { get; set; }
        public required string CityName { get; set; }
        public int StateId { get; set; }

        [ForeignKey("StateId")]
        public required virtual State State { get; set; }
    }
}
