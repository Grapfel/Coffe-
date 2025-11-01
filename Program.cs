using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добрый день! Выберите напиток и нажмите соответствующую цифру: ");
            Console.WriteLine("1 - Эспрессо, 30 рублей");
            Console.WriteLine("2 - Американо, 40 рублей");
            Console.WriteLine("3 - Капучино, 60 рублей");
            Console.WriteLine("4 - Латте, 70 рублей");

            string choise = Console.ReadLine();

            if (choise == "1")
            {
                Console.WriteLine("Вы выбрали Эспрессо за 30 рублей.");
            }

            else if (choise == "2")
            {
                Console.WriteLine("Ваш выбор - Американо за 40 рублей.");
            }

            else if (choise == "3")
            {
                Console.WriteLine("Капучино за 60 рублей - прекрасный выбор.");
            }

            else if (choise == "4")
            {
                Console.WriteLine("Вы выбрали Латте за 70 рублей");
            }

            else
            {
                Console.WriteLine("Ошибка! Выберите напиток 1 - Эспрессо, 2 - Американо, 3 - Капучино, 4 - Латте.");
            }
            Console.ReadLine();
        }
    }
}
