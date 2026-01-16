using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите число:");
                int num = int.Parse(Console.ReadLine());
                Console.Write($"Ваше число: {num}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Нужно вводить только числа");
            }
        }
    }
}
