namespace MvcProject.Data
{
    public class State
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
