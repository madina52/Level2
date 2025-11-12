using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] numbers = new double[15];
            Random random = new Random();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.NextDouble();
            }
            for (int i = 0; i< numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
            Console.WriteLine();

            // Минимальный и максимальный элементы
            double min = numbers[0];
            double max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min) min = numbers[i];
                if (numbers[i] > max) max = numbers[i];
            }

            Console.WriteLine($"Минимальный элемент: {min:F2}");
            Console.WriteLine($"Максимальный элемент: {max:F2}");
            Console.WriteLine($"Разность: {max - min:F2}");

            // Среднее арифметическое
            double sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            double average = sum / numbers.Length;

            Console.WriteLine($"Среднее арифметическое: {average:F2}");
            Console.WriteLine("Элементы больше среднего:");

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > average)
                {
                    Console.WriteLine($"  {numbers[i]:F2}");
                }
            }
        }
    }
}
