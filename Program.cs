using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Bloggen
{
    internal class Program
    {
        //List<string[]> valdes eftersom klasser inte får användas
        // Bloggen representation som en lista av strängvektorer
        // Varje vektor ska innehåller: Titel, Meddelande, Datum
        static List<string[]> bloggInlägg = new List<string[]>();

        static void Main(string[] args)
        {
            // Skriva programmets start och meny
            bool kör = true;

            while (kör)
            {
                // Utskrivt av meny på skärmen
                Console.Clear();
                Console.WriteLine("\tBLOGG MENY");
                Console.WriteLine("1. Skriv ut alla inlägg");
                Console.WriteLine("2. Skriv ett nytt inlägg");
                Console.WriteLine("3. Sök inlägg i bloggen");
                Console.WriteLine("4. Hantera inlägg");
                Console.WriteLine("5. Sortera inlägg efter titel");
                Console.WriteLine("6. Binär söknings algoritm");
                Console.WriteLine("7. Avsluta programmet");
                Console.Write("Gör ett meny val (1-7): ");
                string val = Console.ReadLine(); // Jag väljer att göra inmatning för menyval som en stränga för att det ska vara enklare att hantera körtidsfel.

                //Menyval för bloggen (använda SWITCH-metoden)
                switch (val) // För varje menyval metoder ska skrivas och anropas utanför proggramet för läsbarhet, återanvändbarhet och struktur.
                {
                    case "1":
                        SkrivUtAllaInlägg();
                        break;
                    case "2":
                        SkapaNyttInlägg();
                        break;
                    case "3":
                        SökaInlägg();
                        break;
                    case "4":
                        HanteraInlägg();
                        break;
                    case "5":
                        SorteraEfterTitel();
                        break;
                    case "6":
                        BinärSökningsAlgoritm();
                        break;
                    case "7":
                        kör = false;
                        break;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        break;
                }
                Console.WriteLine();
                Console.WriteLine("Tryck någon tangent för att fortsätta");
                Console.ReadKey(true);
            }
            
        }

        // 1. Skriva ut alla inlägg
        static void SkrivUtAllaInlägg()
        {
            Console.Clear();

            // Om det inte finns inlägg
            if (bloggInlägg.Count == 0)
            {
                Console.WriteLine("Det finns inga inlägg i bloggen.");
            }

            // Skriva ut alla inlägg, för varje inlägg skriva ut nummer, titel, innehåll och datum
            for (int i = 0; i < bloggInlägg.Count; i++)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Inlägg " + (i + 1) + ":");
                Console.WriteLine("Titel: " + bloggInlägg[i][0]);
                Console.WriteLine("Innehåll: " + bloggInlägg[i][1]);
                Console.WriteLine("Datum: " + bloggInlägg[i][2]);
            }
            
        }

        // 2. Skapa ett nytt inlägg
        static void SkapaNyttInlägg()
        {
            Console.Clear();

            //Skapa titel
            Console.Write("Skriv titel: ");
            string title = Console.ReadLine();

            //Skapa innehål
            Console.Write("Skriv innehåll: ");
            string innehåll = Console.ReadLine();

            //Skapa datum
            string datum = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            //Spara inmatningar i en vektor
            string[] post = new string[] { title, innehåll, datum };

            //Lägga till vektor i listan 
            bloggInlägg.Add(post);

            Console.WriteLine();
            Console.WriteLine("Inlägget har sparats.");
        }

        // 3. Enkel linjär sökning baserat på titel
        static void SökaInlägg()
        {
            Console.Clear();

            //Inmatning av sökord
            Console.Write("Ange sökord för titel: ");
            string sökord = Console.ReadLine();

            // En bool för komma ur loopen om det är hittad eller inte
            bool hittad = false;

            // Söka genom alla blogginlägg
            foreach (var post in bloggInlägg)
            {

                // Söka genom titlar med to upper metod, skriva ut inlägg om hittad
                if (sökord.ToUpper() == post[0].ToUpper())
                {
                    Console.WriteLine("\nTitel: " + post[0]);
                    Console.WriteLine("Meddelande: " + post[1]);
                    Console.WriteLine("Datum: " + post[2]);
                    hittad = true;
                }
            }
            
            //Om inte hittad
            if (!hittad)
            {
                Console.Clear();
                Console.WriteLine("Inlägg med angiven titel " + sökord + " hittades inte.");
            }
        }

        // 4. Hantera ett inlägg baserat på index
        static void HanteraInlägg()
        {
            Console.Clear();

            // Skriv ut alla inlägg
            SkrivUtAllaInlägg();
            Console.WriteLine("---------------------------");

            // Ange nummer på inlägget
            Console.WriteLine();
            Console.Write("Ange numret på inlägget du vill hantera: ");

            // Om inlägget finns börja redigera, Try.Parse för att hantera körtidsfel
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= bloggInlägg.Count)
            {
                Console.Clear();
                index = index - 1; // justera index till programmerinsspråk
                Console.WriteLine("\n1. Redigera inlägg");
                Console.WriteLine("2. Radera inlägg");
                Console.Write("Välj alternativ: ");
                string val = Console.ReadLine();

                // Om man vill redigera inlägg
                if (val == "1")
                {
                    Console.Clear();
                    // Skriva in ny titel
                    Console.Write("Skriv in ny titel: ");
                    string nyTitel = Console.ReadLine();
                    // Skriva in ny innehåll
                    Console.Write("Skriv in nytt innehåll: ");
                    string nyInnehåll = Console.ReadLine();
                    // Spara den skrivna inehåll till rätt index
                    bloggInlägg[index][0] = nyTitel;
                    bloggInlägg[index][1] = nyInnehåll;
                    bloggInlägg[index][2] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                    Console.WriteLine();
                    Console.WriteLine("Inlägget har uppdaterats.");
                }

                // Om man vill radera inlägg
                else if (val == "2")
                {
                    bloggInlägg.RemoveAt(index);
                    Console.WriteLine();
                    Console.WriteLine("Inlägget har tagits bort.");
                }

                // Om menyval är ogiltig, körtidsfel
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Ogiltigt val.");
                }
            }

            // Om inlägg existerar inte
            else
            {
                Console.WriteLine();
                Console.WriteLine("Inlägg med nummer " + index + " existerar inte.\nFörsök igen.");
            }
        }

        // 5. Sorterar inläggen med bubblesort efter titel
        static void SorteraEfterTitel()
        {
            Console.Clear();
            // Göra kopian av listan för att inte ändra på den beffintliga och störa dennes ordning
            List<string[]> kopia = new List<string[]>();
            foreach (var post in bloggInlägg)
            {
                // Skapa en nya vektor med samma innehåll
                string[] nyttPost = new string[post.Length];
                for (int i = 0; i < post.Length; i++)
                {
                    nyttPost[i] = post[i];
                }
                kopia.Add(nyttPost);
            }
            
            // Sortera kopian med bubble sort algoritmen
            int antal = kopia.Count;
            
            // Yttre loopen som går igenom hela listan
            for (int i = 0; i < antal - 1; i++)
            {
                // Inre loopen som går igenom element för element
                for (int j = 0; j < antal - i - 1; j++)
                {
                    // Jämföra vektorernas första element i listan
                    if (kopia[j][0].CompareTo(kopia[j + 1][0]) > 0)
                    {
                        // Byta plats på elementen
                        string[] temp = kopia[j];
                        kopia[j] = kopia[j + 1];
                        kopia[j + 1] = temp;
                    }
                }
            }
                // Skriva ut den sorterade kopian
                Console.WriteLine("\nAlla inlägg sorterade efter titel:\n");

            for (int i = 0; i < antal; i++)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Titel: " + kopia[i][0]);
                Console.WriteLine("Innehåll: " + kopia[i][1]);
                Console.WriteLine("Datum: " + kopia[i][2]);
            }
        }

        // 6. Binär sökning algoritm kräver sorterad lista
        static void BinärSökningsAlgoritm()
        {
            Console.Clear();
            //Sortera lista
            // Göra kopian av listan för att inte ändra på den beffintliga och störa dennes ordning
            List<string[]> kopia = new List<string[]>();
            foreach (var post in bloggInlägg)
            {
                // Skapa en nya vektor med samma innehåll
                string[] nyttPost = new string[post.Length];
                for (int i = 0; i < post.Length; i++)
                {
                    nyttPost[i] = post[i];
                }
                kopia.Add(nyttPost);
            }

            // Sortera kopian med bubble sort algoritmen
            int antal = kopia.Count;
            
            // Yttre loopen som går igenom hela listan
            for (int i = 0; i < antal - 1; i++)
            {
                // Inre loopen som går igenom element för element
                for (int j = 0; j < antal - i - 1; j++)
                {
                    // Jämföra vektorernas första element i listan
                    if (kopia[j][0].CompareTo(kopia[j + 1][0]) > 0)
                    {
                        // Byta plats på elementen
                        string[] temp = kopia[j];
                        kopia[j] = kopia[j + 1];
                        kopia[j + 1] = temp;
                    }
                }
            }

            // Skriva metoden för binär sökning

            // Skriva sökordet, använda ToUpper
            Console.Write("Ange exakt titel för att söka med binär sökning: ");
            string sökord = Console.ReadLine().ToUpper();

            // Index för första elementen i lista
            int min = 0;
            // Index för sista elementen i lista
            int max = antal - 1;
            // En bool för komma ur loopen om det är hittad eller inte
            bool hittad = false;

            // Så länge firsta elementen är mindre än sista
            while (min <= max)
            {
                // Mitten mellan första och sista
                int mid = (min + max) / 2;
                // Sträng att jämföra med, använda ToUpper
                string midTitel = kopia[mid][0].ToUpper();

                // Om sökordet ligger efter mitten på lista ta bort ett 
                if (midTitel.CompareTo(sökord) > 0)
                    max = mid - 1;
                // Om sökordet ligger förre mitten på lista lägg till ett
                else if (midTitel.CompareTo(sökord) < 0)
                {
                    min = mid + 1;
                }
                else
                {
                    Console.WriteLine("\nTitel: " + kopia[mid][0]);
                    Console.WriteLine("Meddelande: " + kopia[mid][1]);
                    Console.WriteLine("Datum: " + kopia[mid][2]);
                    hittad = true;
                    break;
                }
            }

            if (!hittad)
            {
                Console.WriteLine();
                Console.WriteLine("Inlägg hittades inte.");
            }
        }
    }
}