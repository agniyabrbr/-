using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size = 0;
            while (true)
            {
                try
                {
                    Console.Write("Введите размер массивов: ");
                    size = int.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка. Введите целое число.");
                }
            }

            //создание необходимых массивов
            double[] array1 = new double[size];
            double[] array2 = new double[size];
            double[] result = new double[size];

            //первый массив
            Console.WriteLine("Введите элементы первого массива:");
            for (int i = 0; i < size; i++)
            {
                while (true)
                {
                    try
                    {
                        array1[i] = double.Parse(Console.ReadLine());
                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка. Введите число");
                    }
                }
            }

            //второй массив
            Console.WriteLine("Введите элементы второго массива:");
            for (int i = 0; i < size; i++)
            {
                while (true)
                {
                    try
                    {
                        array2[i] = double.Parse(Console.ReadLine());

                        //деление на 0?
                        if (array2[i] == 0)
                        {
                            Console.WriteLine("Ошибка. Деление на ноль невозможно");
                            continue;
                        }

                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка. Введите число");
                    }
                }
            }

            //результат
            Console.WriteLine("Результат деления:");
            for (int i = 0; i < size; i++)
            {
                result[i] = array1[i] / array2[i];
                Console.WriteLine($"{array1[i]} / {array2[i]} = {result[i]}");
            }

            //новый массив
            Console.WriteLine("Новый массив:");
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine(result[i] + " ");
            }
           

        }
    }
}
