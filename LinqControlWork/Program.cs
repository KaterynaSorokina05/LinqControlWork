using System.Text;
using LinqControlWork.Variant1_Library;
using LinqControlWork.Variant2_Shop;
using LinqControlWork.Variant3_University;
using LinqControlWork.Variant4_Clinic;

Console.OutputEncoding = Encoding.UTF8;
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

Console.WriteLine("Проєкт готовий до контрольної роботи.");

// На контрольній просто розкоментуй свій варіант:
// using var context = new LibraryContext();
// var queries = new LibraryQueries(context);

// using var context = new ShopContext();
// var queries = new ShopQueries(context);



 using var context = new ClinicContext();
 var queries = new ClinicQueries(context);

Console.WriteLine("=== 1. Лікарі спеціальності 'терапевт' ===");
queries.Task1_PrintDoctorsBySpecialty();

Console.WriteLine("\n=== 2. Пацієнти після 1996 року (словник) ===");
var dict = queries.Task2_GetPatientsAfterYearWithVisits();
foreach (var kv in dict)
    Console.WriteLine($"{kv.Key}: {kv.Value} візит(ів)");

Console.WriteLine("\n=== 3. Статистика вартості прийомів по лікарях ===");
queries.Task3_PrintDoctorCostStats();

Console.WriteLine("\n=== 4. Спільний алфавітний список лікарів і пацієнтів ===");
var allNames = queries.Task4_GetAllNamesSorted();
foreach (var name in allNames)
    Console.WriteLine(name);

Console.WriteLine("\n=== 5. Перший і останній візити кожного пацієнта ===");
queries.Task5_PrintPatientFirstAndLastVisits();

Console.WriteLine("\n=== 6. Статистика по місяцях ===");
queries.Task6_PrintMonthlyStats();

Console.WriteLine("\n=== 7. Були у терапевта і хірурга, але не в офтальмолога ===");
var targetPatients = queries.Task7_GetPatientsBySpecialties();
foreach (var p in targetPatients)
    Console.WriteLine($"#{p.Id} {p.Name} ({p.BirthYear})");


