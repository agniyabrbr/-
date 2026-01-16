using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = {10, 20,30, 40, 50};
            try
            {
                //просим выбрать элемент
                Console.WriteLine("Массив содержит 5 элементов (индексы 0-4)");
                Console.WriteLine("Введите индекс элемента для отображения");

                int index = int.Parse(Console.ReadLine());

                //попытка получить элемент по заданному индексу
                Console.WriteLine($"Элемент с индексом {index}: {numbers[index]}");
            }
            catch (IndexOutOfRangeException)
            {
                //выход за границы массива
                Console.WriteLine("Ошибка: указан неверный индекс");
                Console.WriteLine("Индекс должен быть от 0 до 4");
            }
            catch (FormatException)
            {
                //введено не число
                Console.WriteLine("Ошибка: нужно вводить только числа");
            }

            //программа продолжает работу
            Console.WriteLine("Вывод всего массива");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"numbers[{i}] = {numbers[i]}");
            }
        }
    }
}
