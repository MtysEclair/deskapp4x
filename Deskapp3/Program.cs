using System;

class Program3
{
    static void Main(string[] args)
    {
        Console.Write("Játszunk EZ páratlan-e játékot!");
        Console.ReadLine();
        Console.ReadLine();

        Console.Write("Hány darab számot szeretnél megadni?: ");
        int darabszam = int.Parse(Console.ReadLine());

        
        if (darabszam < 1)
        {
            Console.WriteLine("Hiba: Legalább 1 számot meg kell adnod! A program kilép.");
            Console.ReadLine();
            return;
        }

       
        int[] szamok = new int[darabszam];
        for (int i = 0; i < darabszam; i++)
        {
            Console.Write($"Kérem az {i + 1}. számot: ");
            szamok[i] = int.Parse(Console.ReadLine());
        }

        
        int paratlanokSzama = ParatlanokSzamolasa(szamok);

        
        Console.WriteLine($"\nA beírt számok közül a páratlan számok száma: {paratlanokSzama}");
        Console.ReadLine();


        Console.WriteLine("Viszlát!");
        Console.ReadLine();

        Console.WriteLine("\nNyomj meg egy Enter-t a kilépéshez...");
        Console.ReadLine();
    }

   
    public static int ParatlanokSzamolasa(int[] tomb)
    {
        int db = 0;
        foreach (int szam in tomb)
        {
            if (szam % 2 != 0) 
            {
                db++;
            }
        }
        return db;
    }
}