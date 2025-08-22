using System;

namespace EnkelKalkylator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Enkel Kalkylator ===");
            Console.WriteLine("Välkommen till kalkylatorn!");
            
            bool fortsätt = true;
            
            while (fortsätt)
            {
                try
                {
                    // Få första talet
                    Console.Write("\nAnge första talet: ");
                    double tal1 = Convert.ToDouble(Console.ReadLine());
                    
                    // Få operatorn
                    Console.Write("Ange operation (+, -, *, /): ");
                    string operation = Console.ReadLine();
                    
                    // Få andra talet
                    Console.Write("Ange andra talet: ");
                    double tal2 = Convert.ToDouble(Console.ReadLine());
                    
                    double resultat = 0;
                    bool giltingOperation = true;
                    
                    // Utför beräkning baserat på operation
                    switch (operation)
                    {
                        case "+":
                            resultat = tal1 + tal2;
                            break;
                        case "-":
                            resultat = tal1 - tal2;
                            break;
                        case "*":
                            resultat = tal1 * tal2;
                            break;
                        case "/":
                            if (tal2 == 0)
                            {
                                Console.WriteLine("Fel: Division med noll är inte tillåten!");
                                giltingOperation = false;
                            }
                            else
                            {
                                resultat = tal1 / tal2;
                            }
                            break;
                        default:
                            Console.WriteLine("Fel: Okänd operation!");
                            giltingOperation = false;
                            break;
                    }
                    
                    // Visa resultat om operationen var giltig
                    if (giltingOperation)
                    {
                        Console.WriteLine($"Resultat: {tal1} {operation} {tal2} = {resultat}");
                    }
                    
                    // Fråga om användaren vill fortsätta
                    Console.Write("\nVill du göra en ny beräkning? (j/n): ");
                    string svar = Console.ReadLine().ToLower();
                    
                    if (svar != "j" && svar != "ja")
                    {
                        fortsätt = false;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Fel: Ange ett giltigt tal!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ett oväntat fel uppstod: {ex.Message}");
                }
            }
            
            Console.WriteLine("Tack för att du använde kalkylatorn!");
            Console.WriteLine("Tryck på valfri tangent för att avsluta...");
            Console.ReadKey();
        }
    }
}