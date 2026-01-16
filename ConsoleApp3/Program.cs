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
            try
            {
                Console.WriteLine("Введите возраст:");
                int age = int.Parse(Console.ReadLine());

                if (age < 0)
                {
                    throw new Exception();
                }
                Console.WriteLine("Возраст принят: "+ age);
            }
            catch
            {
                Console.WriteLine("Ошибка: возраст не может быть отрицательным");
            }
        }
    }
}
