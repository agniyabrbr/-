using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch
{   //в этом коде программа падает, тк нет обработки исключения
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите первое число:");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Введите второе число");
            int b = int.Parse(Console.ReadLine());

            //Если б = 0, то программа упадет
            int result = a / b;
            Console.Write(result);
        }
    }
}
