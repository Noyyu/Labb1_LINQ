using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;

namespace Labb1_LINQ
{
    static public class UI
    {
        static public void Menu(Models.EShopContext context)
        {

            List<string> options = new List<string>
             {
                "Get all products in category..",
                "Get suppliers with stock count of X..",
                "Get last months profits",
                "Get top X most sold products..",
                "Get all categories and product-count",
                "Get all orders of minimum X value..",
                "Exit.. "
            };

            List<string> unitAmount = new List<string>
            {
                "3",
                "5",
                "10"
            };

            List<string> cost = new List<string>
            {
                "500",
                "1000",
                "2000",
                "5000"
            };

            bool exit = false;

            while (!exit)
            {
                switch (ChooseMenuItem(options))
                {
                    case 0:
                        Console.Clear();
                        Queries.PrintList(Queries.GetProductListings(context, Queries.GetCategories(context).ElementAt(ChooseMenuItem(Queries.GetCategories(context)))));
                        pressToContune();
                        break;
                    case 1:
                        Console.Clear();
                        Queries.PrintList(Queries.GetSupplierProductBalance(context, int.Parse(unitAmount.ElementAt(ChooseMenuItem(unitAmount)))));
                        pressToContune();
                        break;
                    case 2:
                        Console.Clear();
                        Queries.GetOrderMonthValue(context);
                        pressToContune();
                        break;
                    case 3:
                        Console.Clear();
                        Queries.PrintList(Queries.GetMostSoldProducts(context, int.Parse(unitAmount.ElementAt(ChooseMenuItem(unitAmount)))));
                        pressToContune();
                        break;
                    case 4:
                        Console.Clear();
                        Queries.PrintList(Queries.GetCategoryContents(context));
                        pressToContune();
                        break;
                    case 5:
                        Console.Clear();
                        Queries.PrintList(Queries.GetOrdersByMinValue(context, decimal.Parse(cost.ElementAt(ChooseMenuItem(cost)))));
                        pressToContune();
                        break;
                    case 6:
                        exit = true;
                        break;

                }
            }      
        }

        static private void pressToContune()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }

        static private int ChooseMenuItem( List<String> options)
        {
            string yellow = "\u001b[33m";
            string reset = "\u001b[0m";
            int selectedIdex = 0;
            string menuContent = "";

            while (true)
            {
                Console.Clear();
                menuContent = "";

                //Ritar ut menyn (den vars index är vald blir en fin färg)
                for (int i = 0; i < options.Count; i++)
                {
                    if (i == selectedIdex)
                    {
                        menuContent += $"{yellow}{options[i]}{reset}";
                    }
                    else
                    {
                        menuContent += $"{options[i]}";
                    }

                    // Lägg till radbrytning om det inte är sista raden
                    if (i < options.Count - 1) menuContent += "\n";
                }

                DisplayMessage(menuContent, ConsoleColor.DarkGray);

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if(keyInfo.Key == ConsoleKey.UpArrow)
                {
                    selectedIdex = (selectedIdex == 0) ? options.Count - 1 : selectedIdex - 1; //Om den råkar vara högst upp i listan så kommer den längst ner i listan. 
                }
                else if (keyInfo.Key == ConsoleKey.DownArrow)
                {
                    selectedIdex = (selectedIdex == options.Count - 1) ? 0 : selectedIdex + 1; //Samma sak fast tvärt om
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    return selectedIdex;
                }
            }
        }

        static public void DisplayMessage(string message, ConsoleColor frameColor = ConsoleColor.White, ConsoleColor textcolor = ConsoleColor.White)
        {
            int padding = 4;
            message = message.Replace("\r", "");
            string[] lines = message.Split('\n');

            // Funktion för att räkna BARA synliga tecken
            int GetVisibleLength(string s) => Regex.Replace(s, @"\u001b\[[0-9;]*m", "").Length;

            // Hitta den längsta SYNLIGA strängen
            int maxVisibleLength = 0;
            foreach (string line in lines)
            {
                int visibleLength = GetVisibleLength(line);
                if (visibleLength > maxVisibleLength)
                {
                    maxVisibleLength = visibleLength;
                }
            }

            // Överkant
            WriteColor("╔", frameColor);
            WriteColor(new string('═', maxVisibleLength + padding * 2), frameColor);
            WriteColor("╗\n", frameColor);

            foreach (string line in lines)
            {
                int visibleLength = GetVisibleLength(line);

                WriteColor("║", frameColor);
                WriteColor(new string(' ', padding), frameColor);

                WriteColor(line, textcolor); // Här skriver vi ut originalet (med färg!)

                // Här använder vi den synliga längden för att räkna ut mellanslagen
                int spacesNeeded = (maxVisibleLength - visibleLength) + padding;
                WriteColor(new string(' ', spacesNeeded), frameColor);

                WriteColor("║\n", frameColor);
            }

            // Underkant
            WriteColor("╚", frameColor);
            WriteColor(new string('═', maxVisibleLength + padding * 2), frameColor);
            WriteColor("╝\n", frameColor);
        }

        static private void WriteColor(string text, ConsoleColor color) //Just makes it easier for me to make the leggies on the player to switch colors
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }
    }
}
