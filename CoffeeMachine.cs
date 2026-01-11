using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_CoffeeMachine
{
    public class CoffeeMachine
    {
        // วัตถุดิบ
        int water;
        int coffee;
        int milk;
        int chocolate;

        // constructor
        public CoffeeMachine(int water, int coffee, int milk, int chocolate)
        {
            this.water = water;
            this.coffee = coffee;
            this.milk = milk;
            this.chocolate = chocolate;
        }

        // แสดงสต็อก
        public void ShowStock()
        {
            Console.WriteLine("------ Current Stock ------");
            Console.WriteLine($"Water: {water} g");
            Console.WriteLine($"Coffee: {coffee} g");
            Console.WriteLine($"Milk: {milk} g");
            Console.WriteLine($"Chocolate: {chocolate} g");
            Console.WriteLine("---------------------------");
        }

        // เพิ่มวัตถุดิบ
        public void Refill(int water, int coffee, int milk, int chocolate)
        {
            this.water += water;
            this.coffee += coffee;
            this.milk += milk;
            this.chocolate += chocolate;
            Console.WriteLine("Refill completed.");
            ShowStock();
        }

        // กาแฟดำ
        public void MakeBlackCoffee()
        {
            if (water >= 300 && coffee >= 20)
            {
                water -= 300;
                coffee -= 20;
                Console.WriteLine("Your Black Coffee is ready");
            }
            else
            {
                Console.WriteLine("Not enough ingredients for Black Coffee.");
            }
        }

        // มอคค่า
        public void MakeMocha()
        {
            if (water >= 300 && coffee >= 20 && chocolate >= 10)
            {
                water -= 300;
                coffee -= 20;
                chocolate -= 10;
                Console.WriteLine("Your Mocha is ready");
            }
            else
            {
                Console.WriteLine("Not enough ingredients for Mocha.");
            }
        }

        // ลาเต้
        public void MakeLatte()
        {
            if (water >= 300 && coffee >= 20 && milk >= 10)
            {
                water -= 300;
                coffee -= 20;
                milk -= 10;
                Console.WriteLine("Your Latte is ready");
            }
            else
            {
                Console.WriteLine("Not enough ingredients for Latte.");
            }
        }

        // ช็อกโกแลต
        public void MakeChocolate()
        {
            if (water >= 300 && chocolate >= 20)
            {
                water -= 300;
                chocolate -= 20;
                Console.WriteLine("Your Chocolate is ready");
            }
            else
            {
                Console.WriteLine("Not enough ingredients for Chocolate.");
            }
        }
    }
}