using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] massiv = { 12, 23, 43, 40, 85 };
            for (int i = 0; i < massiv.Length; i++)
            {
                Console.WriteLine(massiv[i]+ " ");
            }
            try
            {
                Console.WriteLine("Введите индекс для отображения элемента (0-4):");
                int index = int.Parse(Console.ReadLine());
                Console.WriteLine($"Элемент с индексом {index}: {massiv[index]}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка. Должно быть введено число");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка. Индекс находится за пределами массива");
            }
            
        }
    }
}
