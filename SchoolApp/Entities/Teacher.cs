namespace SchoolApp.Entities;

public class Teacher
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Sex { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    
    // Navigation properties
    public ICollection<Pupil> Pupils { get; set; } = new List<Pupil>();
}