using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите два числа:");
                int a = int.Parse(Console.ReadLine());
                int b = int.Parse(Console.ReadLine());
                int result = a / b;
                Console.WriteLine($"Результат деления: {result}");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Деление на 0 невозможно");
            }
            catch (FormatException)
            {
                Console.WriteLine("Должны быть введены только числа");
            }
        }
    }
}
