namespace MvcProject.Dtos
{
    public class StudentDto(int id,string name,string email,string contact)
    {
        public int Id { get; } = id;
        public string Name { get; } = name;
        public string Email { get; } = email;
        public string Contact { get; } = contact;


    }
}
