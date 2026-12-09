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