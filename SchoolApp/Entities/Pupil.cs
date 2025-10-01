namespace SchoolApp.Entities;

public class Pupil
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Sex { get; set; } = string.Empty;
    public string ClassNo { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}