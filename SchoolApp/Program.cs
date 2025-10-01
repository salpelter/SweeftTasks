using SchoolApp.Database;
using SchoolApp.Repositories;

var factory = new SchoolAppDbContextFactory();
using var context = factory.CreateDbContext(args);

DbSeeder.Seed(context);

var repo = new SchoolRepository(context);

try
{
    var studentName = "გიორგი";
    var teachers = repo.GetAllTeachersByStudent(studentName);

    if (teachers.Length == 0)
        Console.WriteLine($"No teachers found for student '{studentName}'.");
    else
    {
        Console.WriteLine($"Teachers for '{studentName}':");

        foreach (var teacher in teachers)
            Console.WriteLine($"- {teacher.FirstName} {teacher.LastName} ({teacher.Subject})");
    }
}
catch (ArgumentException ex)
{
    Console.WriteLine($"{ex.Message}");
}