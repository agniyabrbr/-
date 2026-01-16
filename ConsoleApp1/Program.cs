using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string stopWord = Console.ReadLine();
            while (stopWord != "s")
            {
                try
                {
                    Console.Write("Введите первое число:");
                    int a = int.Parse(Console.ReadLine());

                    Console.Write("Введите второе число:");
                    int b = int.Parse(Console.ReadLine());

                    int result = a/b; //попытка выполнить деление
                    Console.Write(result);
                }
                catch (DivideByZeroException)
                {
                    //этот блок выполнится ТОЛЬКО если произошло деление на 0
                    Console.WriteLine("Ошибка: деление на ноль невозможно");
                }
                catch (FormatException)
                {
                   //этот блок выполнится ТОЛЬКО если введено не число
                    Console.WriteLine("Ошибка: нужно вводить только числа");
                }
                catch (Exception ex) 
                {
                    //этот код выполнится при ЛЮБОЙ другой ошибке
                    Console.WriteLine($"Произошла неизвестная ошибка: {ex.Message}");
                }

                Console.WriteLine("Программа продолжает работу");
                stopWord = Console.ReadLine();

            }
        }
    }
}
