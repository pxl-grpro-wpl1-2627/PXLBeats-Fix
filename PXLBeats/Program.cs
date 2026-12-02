using PXLBeats.Models;

namespace PXLBeats
{
    internal class Program
    {
        private static List<FoodTruck> _foodTrucks = new List<FoodTruck>()
        {
            new FoodTruck("Smash & Grill", "Burgers", new List<MenuItem>()
            {
                new MenuItem("Classic Smashburger", "Burger", 4.50m),
                new MenuItem("Double Bacon Cheese", "Burger", 6.00m),
                new MenuItem("Loaded Truffle Fries", "Snack", 3.50m)
            }),
            new FoodTruck("El Sombrero", "Mexicaans", new List<MenuItem>()
            {
                new MenuItem("Pulled Chicken Tacos", "Snack", 4.00m),
                new MenuItem("Nachos Supreme", "Snack", 3.50m),
                new MenuItem("Churros met Chocolade", "Dessert", 2.50m)
            }),
            new FoodTruck("Beats Bar", "Drinks & Bites", new List<MenuItem>()
            {
                new MenuItem("Homemade Iced Tea", "Drink", 1.50m),
                new MenuItem("Festival Mocktail", "Drink", 2.50m),
                new MenuItem("Belgische Wafel", "Dessert", 2.00m)
            })
        };

        private static string[] _promoCodes = { "BEATS5", "PXL10", "HEADLINER20" };
        private static int[] _promoBonuses = { 5, 10, 20 };

        private static string[] _receiptCategories = { "Burger", "Snack", "Drink", "Dessert" };

        static void Main(string[] args)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("        WELKOM OP PXL BEATS FOODTRUCK PLAZA      ");
            Console.WriteLine("=================================================");

            Visitor visitor = RegisterVisitor();

            bool browsingPlaza = true;

            while (browsingPlaza)
            {
                Console.Clear();
                PrintHeader(visitor);

                ShowFoodTrucks();
                Console.WriteLine("0. Verlaat de Foodtruck Plaza en druk je kassabon af");
                Console.Write("\nKies een foodtruck: ");

                //int truckChoice = int.Parse(Console.ReadLine());
                if (int.TryParse(Console.ReadLine(), out int truckChoice) 
                    && truckChoice >= 0 && truckChoice <= _foodTrucks.Count)
                {
                    if (truckChoice == 0)
                    {
                        browsingPlaza = false;
                    }
                    else
                    {
                        FoodTruck selectedTruck = _foodTrucks[truckChoice - 1];
                        VisitFoodTruck(visitor, selectedTruck);
                        browsingPlaza = true; //BUG-13
                    }
                }
                else
                {
                    ShowError("Ongeldige keuze!");
                    Console.ReadLine();
                }
                
            }

            Console.Clear();
            PrintFinalReceipt(visitor);
            Console.WriteLine("\nBedankt voor je bezoek aan PXL Beats! Druk op Enter om af te sluiten...");
            //Console.ReadLine() => semicolon is missing
            Console.ReadLine();
        }

        static Visitor RegisterVisitor()
        {
            Console.Write("Wat is je naam? ");
            string name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Naam mag niet leeg zijn.");
                Console.Write("Wat is je naam? ");
                //name = Console.Readline() => Readline should be ReadLine with a capital L
                name = Console.ReadLine();
            }

            //BUG02 - Loop untill valid wristbandcode:
            string wristbandCode;
            do
            {
                Console.Write("Geef je polsbandcode in (bv. PXL-1234 of VIP-9876): ");
                wristbandCode = Console.ReadLine().Trim().ToUpper();
                if(!IsValidWristbandCode(wristbandCode))
                {
                    ShowError("Ongeldige code!");
                }
                else
                {
                    break;
                }
            } while (true);

            decimal initialCoins = ReadInitialCoins();
            int bonusCoins = AskPromoBonusCoins();

            // Registreer de bezoeker met naam en polsbandcode
            //Visitor visitor = CreateVisitor(wristbandCode, name, initialCoins + bonusCoins);
            //BUG-05: change the order of the parameters
            Visitor visitor = CreateVisitor(name, wristbandCode, initialCoins + bonusCoins);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nWelkom {visitor.Name}! Je polsband ({visitor.WristbandCode}) is geladen met {visitor.BalanceCoins:F2} Coins.");
            if (visitor.IsVip)
            {
                Console.WriteLine("VIP-status gedetecteerd: je krijgt 20% korting op elke bestelling!");
            }
            Console.ResetColor();
            Console.WriteLine("Druk op Enter om de Foodtruck Plaza te betreden...");
            Console.ReadLine();

            return visitor;
        }

        static Visitor CreateVisitor(string name, string wristbandCode, decimal startingCoins)
        {
            return new Visitor(name, wristbandCode, startingCoins);
        }

        static bool IsValidWristbandCode(string code)
        {
            //if (string.IsNullOrWhiteSpace(Code) || code.Length != 8) => the parameter 'code' is written in camelCase   
            if (string.IsNullOrWhiteSpace(code) || code.Length != 8)
            {
                return false;
            }

            bool validPrefix = code.StartsWith("PXL-") || code.StartsWith("VIP-");
            if (!validPrefix)
            {
                return false;
            }

            string digitsPart = code.Substring(4);
            return int.TryParse(digitsPart, out _);
        }

        static decimal ReadInitialCoins()
        {
            while (true)
            {
                Console.Write("Hoeveel Coins wil je opladen op je bandje (min. 5, max. 100)? ");
                if (decimal.TryParse(Console.ReadLine(), out decimal coins) && coins >= 5 && coins <= 100)
                {
                    return coins;
                }
                ShowError("Geef een geldig bedrag in tussen 5 en 100 Coins.");
            }
        }

        static int AskPromoBonusCoins()
        {
            Console.Write("Heb je een promocode? (Druk op Enter om over te slaan): ");
            string promoInput = Console.ReadLine().Trim().ToUpper();

            if (string.IsNullOrEmpty(promoInput))
            {
                return 0;
            }

            int index = Array.IndexOf(_promoCodes, promoInput);

            //BUG-03: Check for index -1
            if(index == -1)
            {
                ShowError("Ongeldige promocode.");
                return 0;
            }

            int bonus = _promoBonuses[index];
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Promocode aanvaard! Je ontvangt {bonus} gratis bonus Coins!");
            Console.ResetColor();
            return bonus;
        }

        static void PrintHeader(Visitor visitor)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine($" Bezoeker: {visitor.Name} ({visitor.WristbandCode}) | VIP: {(visitor.IsVip ? "JA (-20%)" : "NEE")}");
            Console.WriteLine($" Huidig saldo: {visitor.BalanceCoins:F2} Coins | Bestelde items: {visitor.OrderedItems?.Count ?? 0}");
            Console.WriteLine("=================================================");
            Console.ResetColor();
        }

        static void ShowFoodTrucks()
        {
            //BUG-06: correct the index usage
            Console.WriteLine("\nBeschikbare Foodtrucks:");
            for (int i = 0; i < _foodTrucks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_foodTrucks[i].Describe()}");
            }
        }

        static void VisitFoodTruck(Visitor visitor, FoodTruck truck)
        {
            //Console.Clear; => Console.Clear is a method and should be called with backets
            Console.Clear();

            PrintHeader(visitor);
            Console.WriteLine($"\n--- Menu van {truck.Name} ({truck.Cuisine}) ---");

            for (int i = 0; i < truck.Menu.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {truck.Menu[i]}");
            }
            Console.WriteLine("0. Terug naar het overzicht");

            int itemChoice;
            while (true)
            {
                Console.Write($"\nKies een gerecht (0-{truck.Menu.Count}): ");
                if (int.TryParse(Console.ReadLine(), out itemChoice) && itemChoice >= 0 && itemChoice <= truck.Menu.Count)
                {
                    break;
                }
                ShowError($"Ongeldige keuze. Kies een nummer tussen 0 en {truck.Menu.Count}.");
            }

            if (itemChoice == 0)
            {
                return;
            }

            MenuItem chosenItem = truck.Menu[itemChoice - 1];

            if (visitor.TryOrderItem(chosenItem, out decimal paidCoins))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nSmakelijk! Je bestelde '{chosenItem.Name}' voor {paidCoins:F2} Coins.");
                Console.WriteLine($"Nieuw saldo: {visitor.BalanceCoins:F2} Coins.");
                Console.ResetColor();
            }
            else
            {
                ShowError($"\nOnvoldoende Coins! '{chosenItem.Name}' kost {paidCoins:F2} Coins, maar je hebt slechts {visitor.BalanceCoins:F2} Coins.");
            }

            Console.WriteLine("\nDruk op Enter om verder te gaan...");
            Console.ReadLine();
        }

        static void PrintFinalReceipt(Visitor visitor)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine($"        EINDOVERZICHT VOOR {visitor.Name.ToUpper()}");
            Console.WriteLine("=================================================");
            Console.WriteLine($"Polsbandje: {visitor.WristbandCode} ({(visitor.IsVip ? "VIP" : "Standaard")})");
            Console.WriteLine("-------------------------------------------------");

            
            //BUG-14: Print each item in list, not the list
            //Console.WriteLine(visitor.OrderedItems);
            if(visitor.OrderedItems.Count == 0)
            {
                Console.WriteLine("Geen bestellingen geplaatst.");
            }
            else
            {
                Console.WriteLine("Bestelde gerechten & dranken:");
                foreach (MenuItem item in visitor.OrderedItems)
                {
                    Console.WriteLine(item);
                }
            }
     

            Console.WriteLine("\nOverzicht per categorie:");
            int[] categoryCounts = GetCategoryCounts(visitor.OrderedItems);
            for (int i = 0; i < _receiptCategories.Length; i++)
            {
                if (categoryCounts[i] > 0)
                {
                    Console.WriteLine($"- {_receiptCategories[i]}: {categoryCounts[i]} stuk(s)");
                }
            }

            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"Resterend saldo op bandje: {visitor.BalanceCoins:F2} Coins");
            Console.WriteLine("=================================================");
        }

        static int[] GetCategoryCounts(List<MenuItem> items)
        {
            int[] counts = new int[_receiptCategories.Length];

            if (items == null)
            {
                return counts;
            }

            foreach (MenuItem item in items)
            {
                int index = Array.IndexOf(_receiptCategories, item.Category);
                if (index != -1)
                {
                    //BUG-15: increase value for each item in the category
                    counts[index] += 1;
                }
            }

            return counts;
        }

        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
