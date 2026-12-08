using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant3_University;

[Table("students")]
public class Student
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("name")] public string Name { get; set; } = "";
    [Column("group_name")] public string GroupName { get; set; } = "";

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

[Table("courses")]
public class Course
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("title")] public string Title { get; set; } = "";
    [Column("credits")] public short Credits { get; set; }
    [Column("teacher")] public string Teacher { get; set; } = "";

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

[Table("enrollments")]
public class Enrollment
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("student_id")] public int StudentId { get; set; }
    [Column("course_id")] public int CourseId { get; set; }
    [Column("grade")] public short? Grade { get; set; } // NULL: оцінки ще немає

    [ForeignKey(nameof(StudentId))] public Student Student { get; set; } = null!;
    [ForeignKey(nameof(CourseId))] public Course Course { get; set; } = null!;
}

public class UniversityContext : DbContext
{
    private readonly string _connectionString;

    public UniversityContext(string connectionString) => _connectionString = connectionString;

    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql(_connectionString);
}