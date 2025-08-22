using System;

namespace EnkelKalkylator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 🧮 Förbättrad Kalkylator v2.0 ===");
            Console.WriteLine("Välkommen till den förbättrade kalkylatorn!");
            Console.WriteLine("Stödjer: +, -, *, /, %, ^ (potens), sqrt (kvadratrot)");
            
            bool fortsätt = true;
            int antalBeräkningar = 0;
            
            while (fortsätt)
            {
                try
                {
                    Console.WriteLine(new string('-', 50));
                    Console.WriteLine("📋 Tillgängliga operationer:");
                    Console.WriteLine("  +     Addition");
                    Console.WriteLine("  -     Subtraktion");
                    Console.WriteLine("  *     Multiplikation");
                    Console.WriteLine("  /     Division");
                    Console.WriteLine("  %     Modulo (rest)");
                    Console.WriteLine("  ^     Potens");
                    Console.WriteLine("  sqrt  Kvadratrot (behöver bara ett tal)");
                    Console.WriteLine(new string('-', 50));
                    
                    // Få operatorn först
                    string operation = HämtaOperation();
                    
                    // Få första talet
                    double tal1 = HämtaTal("Ange första talet: ");
                    
                    double tal2 = 0;
                    // Vissa operationer behöver bara ett tal
                    if (operation != "sqrt")
                    {
                        tal2 = HämtaTal("Ange andra talet: ");
                    }
                    
                    // Utför beräkning
                    if (UtförBeräkning(tal1, tal2, operation))
                    {
                        antalBeräkningar++;
                    }
                    
                    // Fråga om fortsättning
                    fortsätt = FragaOmFortsättning();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Ett oväntat fel uppstod: {ex.Message}");
                    Console.WriteLine("Försöker igen...");
                }
            }
            
            Console.WriteLine($"\n🎉 Sessionssammanfattning:");
            Console.WriteLine($"Antal genomförda beräkningar: {antalBeräkningar}");
            Console.WriteLine("Tack för att du använde den förbättrade kalkylatorn!");
            Console.WriteLine("Tryck på valfri tangent för att avsluta...");
            Console.ReadKey();
        }
        
        /// <summary>
        /// Hämtar och validerar operation från användaren
        /// </summary>
        static string HämtaOperation()
        {
            while (true)
            {
                Console.Write("🔢 Ange operation: ");
                string operation = Console.ReadLine()?.ToLower().Trim();
                
                switch (operation)
                {
                    case "+":
                    case "-":
                    case "*":
                    case "/":
                    case "%":
                    case "^":
                    case "sqrt":
                        return operation;
                    default:
                        Console.WriteLine("❌ Ogiltig operation! Använd: +, -, *, /, %, ^, sqrt");
                        break;
                }
            }
        }
        
        /// <summary>
        /// Hämtar och validerar ett tal från användaren
        /// </summary>
        static double HämtaTal(string meddelande)
        {
            while (true)
            {
                Console.Write(meddelande);
                string input = Console.ReadLine();
                
                if (double.TryParse(input, out double tal))
                {
                    return tal;
                }
                
                Console.WriteLine("❌ Ogiltigt tal! Försök igen.");
            }
        }
        
        /// <summary>
        /// Utför beräkning baserat på operation
        /// </summary>
        static bool UtförBeräkning(double tal1, double tal2, string operation)
        {
            try
            {
                double resultat = 0;
                string uttryck = "";
                
                switch (operation)
                {
                    case "+":
                        resultat = tal1 + tal2;
                        uttryck = $"{tal1} + {tal2}";
                        break;
                        
                    case "-":
                        resultat = tal1 - tal2;
                        uttryck = $"{tal1} - {tal2}";
                        break;
                        
                    case "*":
                        resultat = tal1 * tal2;
                        uttryck = $"{tal1} × {tal2}";
                        break;
                        
                    case "/":
                        if (tal2 == 0)
                        {
                            Console.WriteLine("❌ Fel: Division med noll är inte tillåten!");
                            return false;
                        }
                        resultat = tal1 / tal2;
                        uttryck = $"{tal1} ÷ {tal2}";
                        break;
                        
                    case "%":
                        if (tal2 == 0)
                        {
                            Console.WriteLine("❌ Fel: Modulo med noll är inte tillåten!");
                            return false;
                        }
                        resultat = tal1 % tal2;
                        uttryck = $"{tal1} % {tal2}";
                        break;
                        
                    case "^":
                        resultat = Math.Pow(tal1, tal2);
                        uttryck = $"{tal1}^{tal2}";
                        break;
                        
                    case "sqrt":
                        if (tal1 < 0)
                        {
                            Console.WriteLine("❌ Fel: Kan inte beräkna kvadratrot av negativt tal!");
                            return false;
                        }
                        resultat = Math.Sqrt(tal1);
                        uttryck = $"√{tal1}";
                        break;
                        
                    default:
                        Console.WriteLine("❌ Fel: Okänd operation!");
                        return false;
                }
                
                // Visa resultat
                Console.WriteLine("\n" + new string('=', 40));
                Console.WriteLine("📊 RESULTAT:");
                Console.WriteLine($"   {uttryck} = {resultat:F6}");
                Console.WriteLine($"   Avrundat: {resultat:F2}");
                Console.WriteLine(new string('=', 40));
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Beräkningsfel: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Frågar användaren om de vill fortsätta
        /// </summary>
        static bool FragaOmFortsättning()
        {
            while (true)
            {
                Console.Write("\n🔄 Vill du göra en ny beräkning? (j/n): ");
                string svar = Console.ReadLine()?.ToLower().Trim();
                
                switch (svar)
                {
                    case "j":
                    case "ja":
                        return true;
                    case "n":
                    case "nej":
                        return false;
                    default:
                        Console.WriteLine("❌ Svara 'j' för ja eller 'n' för nej");
                        break;
                }
            }
        }
    }
}