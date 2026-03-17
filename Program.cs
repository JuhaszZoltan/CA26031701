using System.Text;

const string KalapacsvetesTxt = "..\\..\\..\\data\\kalapacsvetes.txt";
const string MagyarokTxt = "..\\..\\..\\data\\magyarok.txt";

List<Sportolo> sportolok = []; 

using StreamReader sr = new(KalapacsvetesTxt, Encoding.UTF8);
_ = sr.ReadLine();
while (!sr.EndOfStream) sportolok.Add(new(sr.ReadLine()));

Console.WriteLine($"sportolok szama: {sportolok.Count} fo");

var f5hun = sportolok.Where(s => s.OrszagKod == "HUN");

var f5 = f5hun.Average(s => s.Eredmeny);
Console.WriteLine($"magyar sportolok atlageredmenye: {f5:0.00}");


Console.Write("irjon be egy evszamot: ");
if (int.TryParse(Console.ReadLine(), out int f6ev))
{
    var f6 = sportolok.Where(s => s.Datum.Year == f6ev);
    if (f6.Any())
    {
        Console.WriteLine($"\tsportolok szama: {f6.Count()}");
        Console.WriteLine("\tsportolok: ");
        foreach (var s in f6) Console.WriteLine($"\t\t{s.Nev}");
    }
    else Console.WriteLine("\tebben az evben nem volt semmi");
}
else Console.WriteLine("\tnem szám!");

var f7 = sportolok
    .GroupBy(s => s.OrszagKod)
    .OrderBy(g => g.Key);
Console.WriteLine("sportolok szama orszagonkent:");
foreach (var s in f7)
    Console.WriteLine($"\t{s.Key} - {s.Count()} fo");

using StreamWriter sw = new(MagyarokTxt, append:false, Encoding.UTF8);
foreach (var s in f5hun) sw.WriteLine($"{s.Nev};{s.Eredmeny}");
Console.WriteLine($"{MagyarokTxt} kész!");
