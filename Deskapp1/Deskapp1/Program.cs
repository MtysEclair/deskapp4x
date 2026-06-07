using System;

class Program
{
    static void Main()
    {
        Console.Write("Adja meg az első pozitív egész számot: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Adja meg a második pozitív egész számot: ");
        int b = int.Parse(Console.ReadLine());

        double szamtaniKozep = (a + b) / 2.0;
        double mertaniKozep = Math.Sqrt(a * b);

        Console.WriteLine("Számtani közép: " + szamtaniKozep);
        Console.WriteLine("Mértani közép: " + mertaniKozep);
    }
}