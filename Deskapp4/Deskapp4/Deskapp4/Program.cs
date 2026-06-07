using System;

namespace zsuga
{
    public class Kartya
    {
        private int ertek;
        private string szin;

        public int Ertek
        {
            get { return ertek; }
            set { if (value >= 2 && value <= 14) ertek = value; }
        }

        public string Szin
        {
            get { return szin; }
            set { if (value == "piros" || value == "fekete") szin = value; }
        }

        public Kartya(int ertek, string szin)
        {
            this.ertek = (ertek >= 2 && ertek <= 14) ? ertek : 2;
            this.szin = (szin == "piros" || szin == "fekete") ? szin : "piros";
        }

        public Kartya()
        {
            this.ertek = 0;
            this.szin = "piros";
        }

        public override string ToString()
        {
            return $"{szin} {ertek}";
        }
    }

    public class Pakli
    {
        private Kartya[] lapok;
        private readonly string JokerSzin;

        public Pakli(int maxLapszam, string jokerSzin)
        {
            this.JokerSzin = (jokerSzin == "piros" || jokerSzin == "fekete") ? jokerSzin : "fekete";
            this.lapok = new Kartya[maxLapszam];
            PakliFeltoltes();
        }

        public Pakli()
        {
            this.JokerSzin = "fekete";
            this.lapok = new Kartya[52];
            PakliFeltoltes();
        }

        private void PakliFeltoltes()
        {
            Random rnd = new Random();
            string[] szinek = { "piros", "fekete" };

            for (int i = 0; i < lapok.Length; i++)
            {
                int randomErtek = rnd.Next(2, 15);
                string randomSzin = szinek[rnd.Next(0, 2)];
                lapok[i] = new Kartya(randomErtek, randomSzin);
            }
        }

        public void OsszesLap()
        {
            foreach (var lap in lapok)
            {
                Console.WriteLine(lap.ToString());
            }
        }

        public override string ToString()
        {
            return $"{lapok.Length} lapos kartyapakli {JokerSzin} joker szinnel";
        }

        public int BlackJackLight(int hanyLap)
        {
            int osszeg = 0;
            int neezndoLapok = Math.Min(hanyLap, lapok.Length);

            for (int i = 0; i < neezndoLapok; i++)
            {
                if (lapok[i].Szin != JokerSzin)
                    osszeg += (int)Math.Ceiling(lapok[i].Ertek / 2.0);
                else
                    osszeg += lapok[i].Ertek;
            }
            return osszeg;
        }
    }
}