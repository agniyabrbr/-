using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] massiv = new int[5];
            Console.WriteLine("Введите элементы массива");
            for (int i = 0; i < massiv.Length; i++)
            {
                while (true)
                {
                    try
                    {
                        
                        massiv[i] = int.Parse(Console.ReadLine());
                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка. Должно быть введено целое число");
                    }
                }
                
            }
            Console.WriteLine("Полученный массив:");
            for (int a = 0; a < massiv.Length; a++)
            {
                Console.WriteLine(massiv[a] + " ");
            }
        }
    }
}
