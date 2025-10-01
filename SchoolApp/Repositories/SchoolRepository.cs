using SchoolApp.Database;
using SchoolApp.Entities;

namespace SchoolApp.Repositories;

public class SchoolRepository(SchoolAppDbContext context)
{
    private readonly SchoolAppDbContext _context = context;

    public Teacher[] GetAllTeachersByStudent(string studentName)
    {
        if (string.IsNullOrWhiteSpace(studentName))
            throw new ArgumentException("Student name can't be null or empty.", nameof(studentName));

        var teachers = _context.Teachers
            .Where(t => t.Pupils.Any(p => p.FirstName == studentName))
            .ToArray();

        return teachers;
    }
}
