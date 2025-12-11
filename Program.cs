namespace Lotto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Schreiben Sie ein Lottoprogramm (6 aus 49)

Erstellen sie eine Klasse "Lotto":
Dieses soll ein Array enthalten, das zufallsbasiert 6 Gewinnzahlen beinhaltet.
(Nutzen Sie dazu ein random-Objekt).

Nun sollte der Anwender 6 Zahlen aus 49 auswählen, die mit den Gewinnzahlen
verglichen werden müssen und es ausgegeben wird, wieviele "Richtige" er hat.

Zu beachtende Schritte:
1. User-Eingaben der 6 getippten Zahlen => Speicherung in einem Array
2. 6 zufällige Zahlen zwischen 1 und 49 "ziehen" => Speicherung in einem neuen Array
3. Vergleich der getippten und gezogenen Zahlen => Speicherung der Anzahl der "Richtigen"
4. Ausgabe der gezogenen Zahlen, der getippten Zahlen und der Anzahl der "Richtigen"*/


            bool checkzahl = true;
            Random rnd = new Random();
            int zahl;
            int z = 0;
            int rndZahl;
            int gezogeneZahl = 0;
            int[] UserZahlen = new int[6];
            int[] LottoZahlen = new int[6];
            int[] GezogeneZahlen = new int[6];


            //Console.Clear();
            Console.WriteLine();
            Console.WriteLine("       ***LOTTO SPIEL***");
            Console.WriteLine();
            Console.WriteLine("  #     ##   #####  #####   ##");
            Console.WriteLine("  #    #  #    #      #    #  #");
            Console.WriteLine("  #    #  #    #      #    #  #");
            Console.WriteLine("  ###   ##     #      #     ##");
            Console.WriteLine();
            Console.WriteLine("Geben sie die 6 Zahlen ein:");
            do
            {
                Console.Write($"Zahl {z + 1}: ");
                checkzahl = int.TryParse(Console.ReadLine(), out zahl);


                if (checkzahl == false)
                {
                    Console.WriteLine("Geben Sie die Ziffern (0-9) ein!");

                }
                else if (zahl < 1 || zahl > 49)
                {
                    checkzahl = false;
                    Console.WriteLine("Geben Sie die Zahl (1-49) ein!");
                }
                else if (checkzahl == true)
                {
                    //if(UserZahlen.Contains(zahl))
                    if (UserZahlen[0] == zahl || UserZahlen[1] == zahl || UserZahlen[2] == zahl || UserZahlen[3] == zahl || UserZahlen[4] == zahl || UserZahlen[5] == zahl)
                        Console.WriteLine("Sie haben bereits diese Zahl eingegeben. Geben Sie eine andere Zahl ein");
                    
                    else
                    {
                        UserZahlen[z] = zahl;
                        //Console.WriteLine(zahl);
                        z++;
                    }
                }
            }
            while (checkzahl == false || z < 6);

            Console.WriteLine();
            Console.WriteLine("Ihre Zahlen sind:");
            for (int i = 0; i < UserZahlen.Length; i++)
                Console.Write(UserZahlen[i] + " ");
            
            //generieren Lotto Zahlen
            //Console.WriteLine("Alle generierten Zahlen:");
            for (int i = 0; i < LottoZahlen.Length; i++)
            {
                rndZahl = rnd.Next(1, 50);
                //Console.Write(rndZahl + " ");
                if (LottoZahlen[0] == rndZahl || LottoZahlen[1] == rndZahl || LottoZahlen[2] == rndZahl || LottoZahlen[3] == rndZahl || LottoZahlen[4] == rndZahl || LottoZahlen[5] == rndZahl)
                    i--;
                else LottoZahlen[i] = rndZahl;
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Lotto Zahlen sind:");
            for (int i = 0; i < LottoZahlen.Length; i++)
                Console.Write(LottoZahlen[i] + " ");
            Console.WriteLine();

            for (int i = 0; i < UserZahlen.Length; i++)
                for (int j = 0; j < LottoZahlen.Length; j++)
                    if (UserZahlen[i] == LottoZahlen[j])
                    {
                        GezogeneZahlen[i] = UserZahlen[i];
                        gezogeneZahl++;
                    }
            //for (int i = 0; i > UserZahlen.Length; i++)
            //    if (UserZahlen.Contains(LottoZahlen[i]))
            //        gezogeneZahl++;

            Console.WriteLine();
            Console.WriteLine($"Sie haben {gezogeneZahl} Zahl/Zahlen richtig gezogen:");
            for (int i = 0; i < GezogeneZahlen.Length; i++)
                Console.Write(GezogeneZahlen[i] + " ");
            Console.WriteLine();
            Console.WriteLine();
        }
    }
}

