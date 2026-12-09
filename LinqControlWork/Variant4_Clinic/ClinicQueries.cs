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

    public Dictionary<string, int> Task2_GetPatientsAfterYearWithVisits(short year)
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



}