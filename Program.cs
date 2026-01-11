using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_CoffeeMachine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // สร้างเครื่องชงกาแฟ
            CoffeeMachine machine = new CoffeeMachine(
                water: 2000,
                coffee: 500,
                milk: 200,
                chocolate: 200
            );

            while (true)
            {
                Console.WriteLine("=================================");
                Console.WriteLine(" Welcome to Coffee Machine ");
                Console.WriteLine("=================================");
                Console.WriteLine("1: Black Coffee");
                Console.WriteLine("2: Mocha");
                Console.WriteLine("3: Latte");
                Console.WriteLine("4: Chocolate");
                Console.WriteLine("5: Show Stock");
                Console.WriteLine("6: Refill Ingredients");
                Console.WriteLine("0: Exit");
                Console.WriteLine("=================================");
                Console.Write("Select menu: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        machine.MakeBlackCoffee();
                        break;

                    case "2":
                        machine.MakeMocha();
                        break;

                    case "3":
                        machine.MakeLatte();
                        break;

                    case "4":
                        machine.MakeChocolate();
                        break;

                    case "5":
                        machine.ShowStock();
                        break;

                    case "6":
                        Console.Write("Add Water (g): ");
                        int w = int.Parse(Console.ReadLine());

                        Console.Write("Add Coffee (g): ");
                        int c = int.Parse(Console.ReadLine());

                        Console.Write("Add Milk (g): ");
                        int m = int.Parse(Console.ReadLine());

                        Console.Write("Add Chocolate (g): ");
                        int ch = int.Parse(Console.ReadLine());

                        machine.Refill(w, c, m, ch);
                        break;

                    case "0":
                        Console.WriteLine("Thank you. Goodbye");
                        return;

                    default:
                        Console.WriteLine("Invalid menu. Try again.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}