using System;

class Program2
{
    static void Main(string[] args)
    {
        Console.Write("Üdvözöllek! A csoda számológép vagyok!");
        Console.ReadLine();


        Console.Write("Add meg az első számot: ");
        double szam1 = double.Parse(Console.ReadLine());
        
        Console.Write("Add meg az operatort: ");
        string op = Console.ReadLine();

        Console.Write("Add meg a második számot: ");
        double szam2 = double.Parse(Console.ReadLine());

        double eredmeny = 0;

        
        switch (op)
        {
            case "+":
                eredmeny = szam1 + szam2;
                break;
            case "-":
                eredmeny = szam1 - szam2;
                break;
            case "x":
                eredmeny = szam1 * szam2;
                break;
            case "/":
                if (szam2 == 0)
                {
                    Console.WriteLine("Hiba: Nullával való osztás!");
                    Console.ReadLine();
                    return;
                }
                eredmeny = szam1 / szam2;
                break;
            default:
                Console.WriteLine("Egy vagy több adatot helytelenül adtál meg! Próbáld újra!");
                Console.ReadLine();
                return;
        }

        
        Console.WriteLine($"{szam1}{op}{szam2}={eredmeny}");

        Console.WriteLine("Gratulálok, egy matek zseni vagy!");


        Console.ReadLine();
    }
}