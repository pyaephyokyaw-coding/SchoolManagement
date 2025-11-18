namespace School.Data.Models;

public class Stuff
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Role { get; set; } = "";
    public DateTime DateOfBirth { get; set; } = DateTime.Today;
    public string? Address { get; set; } = "";
}
