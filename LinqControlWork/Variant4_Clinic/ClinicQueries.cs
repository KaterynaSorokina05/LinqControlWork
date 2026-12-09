using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant4_Clinic;

public class ClinicQueries
{
    private readonly ClinicContext _context;

    public ClinicQueries(ClinicContext context) => _context = context;

    // Сюди додаватимеш методи Task1 ... Task8 із параметрами
    // 1. Лікарі певної спеціальності, відсортовані за кількістю пацієнтів та іменем
    public void Task1_PrintDoctorsBySpecialty()
    {
        var result = _context.Doctors
            .Where(d => d.Specialty == "терапевт")
            .Select(d => new
            {
                d.Name,
                PatientsCount = d.Appointments.Select(a => a.PatientId).Distinct().Count()
            })
            .OrderByDescending(x => x.PatientsCount)
            .ThenBy(x => x.Name)
            .ToList();

        foreach (var d in result)
        {
            Console.WriteLine($"{d.Name} — унікальних пацієнтів: {d.PatientsCount}");
        }
    }

    // 2.	Пацієнти, народжені після 1996, з кількістю їхніх візитів. У форматі словника

    public Dictionary<string, int> Task2_GetPatientsAfterYearWithVisits()
    {
        return _context.Patients
            .Where(p => p.BirthYear > 1996)
            .Select(p => new
            {
                p.Id,
                p.Name,
                VisitsCount = p.Appointments.Count()
            })
            .ToList()
            .ToDictionary(x => $"{x.Name} (ID {x.Id})", x => x.VisitsCount);
    }

    //3.	Для кожного лікаря сума, середня, мінімальна та максимальна вартість прийомів.
    public void Task3_PrintDoctorCostStats()
    {
        var result = _context.Doctors
            .Select(d => new
            {
                d.Name,
                TotalCost = d.Appointments.Where(a => a.Cost != null).Sum(a => a.Cost) ?? 0m,
                AvgCost = d.Appointments.Where(a => a.Cost != null).Average(a => a.Cost),
                MinCost = d.Appointments.Where(a => a.Cost != null).Min(a => a.Cost),
                MaxCost = d.Appointments.Where(a => a.Cost != null).Max(a => a.Cost)
            })
            .OrderBy(x => x.Name)
            .ToList();

        foreach (var x in result)
        {
            string avg = x.AvgCost.HasValue ? $"{x.AvgCost.Value:F2}" : "-";
            string min = x.MinCost.HasValue ? $"{x.MinCost.Value:F2}" : "-";
            string max = x.MaxCost.HasValue ? $"{x.MaxCost.Value:F2}" : "-";
            Console.WriteLine($"{x.Name} | сума: {x.TotalCost:F2} | сер.: {avg} | мін.: {min} | макс.: {max}");
        }
    }

    //4.	Один алфавітний список імен усіх лікарів і пацієнтів, сортований за прізвищем, тоді іменем, а потім по-батькові.

    public List<string> Task4_GetAllNamesSorted()
    {
        var ukComparer = StringComparer.Create(new CultureInfo("uk-UA"), ignoreCase: true);

        var doctorNames = _context.Doctors.Select(d => d.Name).ToList();
        var patientNames = _context.Patients.Select(p => p.Name).ToList();

        return doctorNames
            .Concat(patientNames)
            .Select(fullName => new
            {
                FullName = fullName,
                Parts = fullName.Split(new[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries)
            })
            .OrderBy(x => x.Parts.Length > 0 ? x.Parts[0] : "", ukComparer)
            .ThenBy(x => x.Parts.Length > 1 ? x.Parts[1] : "", ukComparer)
            .ThenBy(x => x.Parts.Length > 2 ? x.Parts[2] : "", ukComparer)
            .Select(x => x.FullName)
            .ToList();
    }

    //5	Для кожного пацієнта вивести дати його першого і останнього візитів.
    public void Task5_PrintPatientFirstAndLastVisits()
    {
        var result = _context.Patients
            .Select(p => new
            {
                p.Id,
                p.Name,
                FirstVisit = p.Appointments.Min(a => (DateTime?)a.AppointmentDate),
                LastVisit = p.Appointments.Max(a => (DateTime?)a.AppointmentDate)
            })
            .OrderBy(x => x.Id)
            .ToList();

        foreach (var x in result)
        {
            string first = x.FirstVisit.HasValue ? $"{x.FirstVisit.Value:dd.MM.yyyy HH:mm}" : "-";
            string last = x.LastVisit.HasValue ? $"{x.LastVisit.Value:dd.MM.yyyy HH:mm}" : "-";
            Console.WriteLine($"#{x.Id} {x.Name} | перший: {first} | останній: {last}");
        }
    }

    //6.	Для кожного місяця виведіть кількість прийомів і сумарну вартість. Місяці розташуйте від найприбутковішого до найменш прибуткового.
    public void Task6_PrintMonthlyStats()
    {
        var result = _context.Appointments
            .GroupBy(a => new { a.AppointmentDate.Year, a.AppointmentDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                AppointmentsCount = g.Count(),
                TotalCost = g.Sum(a => a.Cost) ?? 0m
            })
            .OrderByDescending(x => x.TotalCost)
            .ToList();

        foreach (var x in result)
        {
            Console.WriteLine($"{x.Year}-{x.Month:D2} | прийомів: {x.AppointmentsCount} | сума: {x.TotalCost:F2} грн");
        }
    }

    //7 7.	Пацієнти, які були і у терапевта, і у хірурга, але не були в офтальмолога.
    public List<Patient> Task7_GetPatientsBySpecialties()
    {
        return _context.Patients
            .Where(p => p.Appointments.Any(a => a.Doctor.Specialty == "терапевт")
                     && p.Appointments.Any(a => a.Doctor.Specialty == "хірург")
                     && !p.Appointments.Any(a => a.Doctor.Specialty == "офтальмолог"))
            .OrderBy(p => p.Name)
            .ToList();
    }

    //8.

    }