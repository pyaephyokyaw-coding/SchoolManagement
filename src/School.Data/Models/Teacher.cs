namespace School.Data.Models;

public class Teacher
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
