using Microsoft.EntityFrameworkCore;
using SchoolApp.Entities;

namespace SchoolApp.Database;

public static class DbSeeder
{
    public static void Seed(SchoolAppDbContext context)
    {
        context.Database.Migrate();

        if (context.Teachers.Any() || context.Pupils.Any())
            return;

        var teachers = new List<Teacher>
        {
            new Teacher { FirstName = "Manana", LastName = "Khachidze", Sex = "F", Subject = "History" },
            new Teacher { FirstName = "Magda", LastName = "Tsintsadze", Sex = "F", Subject = "Biology" },
            new Teacher { FirstName = "Zaza", LastName = "Khechinashvili", Sex = "M", Subject = "Mathematics" }
        };

        var pupils = new List<Pupil>
        {
            new Pupil { FirstName = "John", LastName = "Doe", Sex = "M", ClassNo = "8A" },
            new Pupil { FirstName = "გიორგი", LastName = "Doe", Sex = "M", ClassNo = "7B" },
            new Pupil { FirstName = "Jane", LastName = "Doe", Sex = "F", ClassNo = "6A" }
        };

        // relationships for the junction table
        teachers[0].Pupils.Add(pupils[0]);
        teachers[0].Pupils.Add(pupils[1]);
        teachers[0].Pupils.Add(pupils[2]);

        teachers[1].Pupils.Add(pupils[1]);
        teachers[1].Pupils.Add(pupils[2]);

        teachers[2].Pupils.Add(pupils[2]);

        context.Teachers.AddRange(teachers);
        context.Pupils.AddRange(pupils);

        context.SaveChanges();
    }
}