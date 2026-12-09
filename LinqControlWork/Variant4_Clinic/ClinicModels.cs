using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant4_Clinic;

[Table("doctors")]
public class Doctor
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("name")] public string Name { get; set; } = "";
    [Column("specialty")] public string Specialty { get; set; } = "";

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

[Table("patients")]
public class Patient
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("name")] public string Name { get; set; } = "";
    [Column("birth_year")] public short BirthYear { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

[Table("appointments")]
public class Appointment
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("doctor_id")] public int DoctorId { get; set; }
    [Column("patient_id")] public int PatientId { get; set; }
    [Column("appointment_date")] public DateTime AppointmentDate { get; set; }
    [Column("cost")] public decimal? Cost { get; set; } // NULL: вартість ще не визначена

    [ForeignKey(nameof(DoctorId))] public Doctor Doctor { get; set; } = null!;
    [ForeignKey(nameof(PatientId))] public Patient Patient { get; set; } = null!;
}

public class ClinicContext : DbContext
{
    public DbSet<Doctor> Doctors { get; set; } = null!;
    public DbSet<Patient> Patients { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Variant4_Clinic;Username=postgres;Password=1234;");
}