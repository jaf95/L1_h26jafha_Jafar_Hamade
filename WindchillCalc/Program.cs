using System;
using System.Globalization;

namespace WindchillCalc
{
    class Program
    {
        static void Main(string[] args)
        {
            // Använd svensk kultur så att decimalkomma funkar vid inmatning och utskrift
            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");

            bool kör = true;

            // Huvudloop – kör så länge användaren inte valt att avsluta
            while (kör)
            {
                // Skriv ut meny
                Console.WriteLine();
                Console.WriteLine("=== Wind chill-kalkylator ===");
                Console.WriteLine("1. Beräkna Wind chill-faktor");
                Console.WriteLine("2. Avsluta");
                Console.Write("Välj ett alternativ: ");

                string? val = Console.ReadLine();

                // Hantera menyvalet med switch
                switch (val)
                {
                    case "1":
                        BeräknaWindchill();
                        break;

                    case "2":
                        kör = false;
                        Console.WriteLine("Programmet avslutas. Ha det bra!");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        break;
                }
            }
        }

        static void BeräknaWindchill()
        {
            // Läs in temperatur
            double temperatur = LäsInDouble("Ange utetemperatur i Celsius: ");

            // Läs in vindhastighet
            double vindhastighet = LäsInDouble("Ange vindhastighet (ett tal): ");

            // Fråga om enheten tills användaren svarar 1 eller 2
            string? enhet;
            while (true)
            {
                Console.Write("Är vindhastigheten i (1) km/h eller (2) m/s? ");
                enhet = Console.ReadLine();

                if (enhet == "1" || enhet == "2")
                {
                    break;
                }
                Console.WriteLine("Ogiltigt val – skriv 1 eller 2.");
            }

            // Om m/s – räkna om till km/h (m/s * 3,6 = km/h)
            if (enhet == "2")
            {
                vindhastighet = vindhastighet * 3.6;
                Console.WriteLine($"Omräknat till km/h: {vindhastighet.ToString("F1")}");
            }

            // Beräkna WCT enligt formeln
            // WCT = 13.12 + 0.6215 * T - 11.37 * V^0.16 + 0.3965 * T * V^0.16
            double wct = 13.12
                       + 0.6215 * temperatur
                       - 11.37 * Math.Pow(vindhastighet, 0.16)
                       + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

            // Skriv ut resultatet med en decimal
            Console.WriteLine();
            Console.WriteLine($"Wind chill-faktorn är {wct.ToString("F1")} grader.");

            // Klassificera WCT-värdet med en if-else-kedja
            // Ordningen är viktig – varje villkor förutsätter att de tidigare var falska
            if (wct > -25)
            {
                Console.WriteLine("Klassificering: Kallt");
            }
            else if (wct >= -35)
            {
                // Här vet vi att wct <= -25 (annars hade första villkoret slagit till)
                Console.WriteLine("Klassificering: Mycket kallt");
            }
            else if (wct >= -60)
            {
                // Här vet vi att wct < -35
                Console.WriteLine("Klassificering: Risk för frostskada");
            }
            else
            {
                // wct < -60
                Console.WriteLine("Klassificering: Stor risk för frostskada");
            }
        }

        // Hjälpmetod som läser in ett double-värde och hanterar felaktig inmatning
        static double LäsInDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? inmatning = Console.ReadLine();

                // TryParse returnerar true om konverteringen lyckades
                if (double.TryParse(inmatning, out double resultat))
                {
                    return resultat;
                }

                Console.WriteLine("Ogiltig inmatning – ange ett tal (t.ex. 3,5 eller -10).");
            }
        }
    }
}