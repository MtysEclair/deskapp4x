using System;
using zsuga; 

namespace futtat
{
    class Futtat
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Itt a játék ideje!");
            Console.ReadLine();

            Console.Write("Add meg a kártyapakli méretét (pl. 52, vagy 0 a default-hoz): ");
            int pakliMeret = int.Parse(Console.ReadLine());

            Console.Write("Hány lapot szeretnél megnézni a blackjack játékban?: ");
            int megnezendoLapok = int.Parse(Console.ReadLine());

            Console.WriteLine("\n--- JÁTÉK INDÍTÁSA ---\n");

            
            Pakli pakli;
            if (pakliMeret > 0)
            {
                pakli = new Pakli(pakliMeret, "fekete");
            }
            else
            {
                pakli = new Pakli(); 
            }

            
            Console.WriteLine($"Létrehozva: {pakli}");
            Console.WriteLine("\nA pakli kártyái (véletlenszerűen generálva):");
            pakli.OsszesLap();
            Console.WriteLine("------------------------------------------");

            int eredmeny = pakli.BlackJackLight(megnezendoLapok);
            Console.WriteLine($"\nEredmény: {megnezendoLapok} lap után a kártyák értékének összege: {eredmeny}");
            Console.ReadLine();

            Console.WriteLine("Jó játék volt! Pá-pá!");
            Console.ReadLine();

            Console.WriteLine("\nNyomj meg egy Enter-t a kilépéshez...");
            Console.ReadLine();
        }
    }
}