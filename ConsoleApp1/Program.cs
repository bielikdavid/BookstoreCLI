using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

List<Book> books = [];

#region read file
#nullable disable

const string FilePath = "..\\..\\..\\data\\bookstore_stock.csv";

using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var t = sr.ReadLine().Split(',');
    books.Add(new()
    {
        Id = int.Parse(t[0]),
        Genre = t[1],
        Publisher = t[2],
        Author = t[3],
        Title = t[4],
        Year = int.Parse(t[5]),
        Price = int.Parse(t[6]),
        StockQty = int.Parse(t[7]),
        Rating = float.Parse(t[8].Replace('.', ','))
    });
}



var f001 = books.Count();
Console.WriteLine($" 1. feladat: A kínálatban lévő könyvek száma: {f001}");

var f002 = books.Count(b => b.StockQty == 0);
Console.WriteLine($" 2. feladat: Elfogyott könyvek száma: {f002}");

var f003 = books.Any(b => b.Price > 15000);
Console.WriteLine($" 3. feladat: {f003}");

var f004 = books.MaxBy(b => b.Price);
Console.WriteLine($" 4. feladat: A legdrágább könyv adatai: \n{f004}");

var f005 = books.Single(b => b.Title == "Csillagkikötő");
Console.WriteLine($"5. feladat: A „Csillagkikötő” adatai: \n{f005}");

var f006 = books.FirstOrDefault(b => b.Publisher == "Napfolt Kiadó" && b.Price > 3000 && b.Genre == "szakácskönyv");
Console.WriteLine(f006 is null
    ? " 6. feladat: Nincs ilyen könyv."
    : $"elso 3000 HUF alatti szakácskönyv:\n{f006}");

var f007 = books.Where(b => b.Genre == "Krimi").Average (b=> b.Price);
Console.WriteLine($" 7. feladat: A krimik átlagára: {f007:C0}");

var f008= books.Where(b => b.Genre == "Sci-fi").Min(b=> b.Year);
Console.WriteLine($" 8. feladat: A legrégebbi sci-fi megjelenési éve:{f008}");

var f009 = books.Where(b => b.Year < 2015).Sum(b => b.Price * b.StockQty);
Console.WriteLine($" 9. feladat: A 2015 előtt megjelent könyvek készletének értéke:{f009:C0}");

var f010 = books.Where(b => b.Genre == "Fantasy").MaxBy(b=> b.Rating);
Console.WriteLine($"10. feladat: A legjobb értékelésű fantasy: \n{f010:C0}");

//var f011 = books.OrderBy(b => b.Author);
//foreach (var b in f011) Console.WriteLine($"{$"{b.Author }",-25}");


var f012 = books.OrderByDescending(b => b.Price).Take(3);
Console.WriteLine($"12. feladat: A kirakat alsó polcára kerül:");
foreach (var b in f012) Console.WriteLine($"{$"\t{b.Title + " (" + b.Price + "Ft)"}",-25}");

var f013 = books.Where(b => b.Genre == "Gyerekkönyv" || b.Genre == "Ifjúsági").OrderBy(b => b.Price).Take(3);
Console.WriteLine($"13.feladat: Ajándékötletek gyerekeknek: ");
foreach (var b in f013) Console.WriteLine($"{$"\t{b.Title + " " + "("+ b.Genre + ", " + b.Price + "Ft)"}",-25}");

var f014 = books.Where(b => b.StockQty == 0).OrderBy(b => b.Publisher);
Console.WriteLine($"14. feladat: Utánrendelési lista: ");
foreach (var b in f014) Console.WriteLine($"{$"\t{b.Publisher +":" + " " + b.Title}",-25}");

Console.WriteLine("15.feladat: Kérem, adja meg egy szerző nevét:"); var Szerzo = Console.ReadLine();
var f015 = books.Where(b => b.Author == Szerzo).OrderBy(b => b.Year);
foreach (var b in f015) Console.WriteLine($"{$"\t{b.Year + ":" + " " + b.Title}",-25}");

var f017 = books.Where(b => b.StockQty > 0).OrderByDescending(b => b.Rating).ThenBy(b => b.Price).Take(5);
foreach (var b in f017) Console.WriteLine($"{$"\t{b.Title + "\t" + b.Author + "\t " + b.Rating + "\t "}{b.Price:C0}",-25}");











#endregion