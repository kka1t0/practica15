using practica15;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace practica11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------- Задание 1 ---------");

            var robot = new Robot("Robot", 80);
            robot.Work();
            robot.Work();
            robot.Charge();
            robot.Work();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 2 ---------");

            Fan fan = new Fan();
            fan.TurnOn();
            fan.Info();
            fan.TurnOff();
            fan.Info();

            Lamp lamp = new Lamp();
            lamp.TurnOn();
            lamp.Info();
            lamp.TurnOff();
            lamp.Info();

            lamp.SetLevel(30);
            lamp.Info();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 3 ---------");

            Phone phone = new Phone(15000, 6);
            Laptop laptop = new Laptop(50000);
            Console.WriteLine($"Общая стоимость: {phone.Price() + laptop.Price()}");
            Console.WriteLine($"Гарантия на телефон: {phone.Warrant()}");

            Console.WriteLine();

            Console.WriteLine("--------- Задание 4 ---------");

            Warrior warrior = new Warrior();
            warrior.Attack();

            Mage mage = new Mage();
            mage.Attack();
            mage.Heal();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 5 ---------");

            BankAccount account1 = new BankAccount("Иван", 1000);
            BankAccount account2 = new BankAccount("Петр", 500);
            account1.TransferTo(300, account2);
            Console.WriteLine($"Баланс {account1.Owner}: {account1.Balance}");
            Console.WriteLine($"Баланс {account2.Owner}: {account2.Balance}");

            Console.WriteLine();

            Console.ReadKey();
        }
    }
}