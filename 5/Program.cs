using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 0;
            int m = 0;
            int sum = 0;
            while (true)
            {
                try
                {
                    Console.WriteLine("Введите количество строк");
                    n = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка. Должно быть введено целое число");
                }
            }
            while (true)
            {
                try
                {
                    Console.WriteLine("Введите количество столбцов");
                    m = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка. Должно быть введено целое число");
                }
            }
            int[,] array = new int[n,m];
            Console.WriteLine($"Введите элементы массива {n}x{m}:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    while (true)
                    {
                        try
                        {
                            array[i, j] = int.Parse(Console.ReadLine());
                            break;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ошибка. Должно быть введено целое число");
                        }
                    }
                }
            }
            Console.WriteLine("Полученный массив:");
            for (int i = 0;i < n; i++)
            {
                for (int j = 0;j < m; j++)
                {
                    Console.WriteLine(array[i, j]+ " ");
                    sum += array[i, j];
                }
                Console.WriteLine();
            }
            Console.Write($"Сумма элементов массива: {sum}");
        }
    }
}
