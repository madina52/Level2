using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] strings = { "apple", "banana", "orange", "grape", "pineapple", "kiwi" };

            // Самая длинная строка
            string longestString = strings[0];
            for (int i = 1; i < strings.Length; i++)
            {
                if (strings[i].Length > longestString.Length)
                {
                    longestString = strings[i];
                }
            }
            Console.WriteLine($"Самая длинная строка: '{longestString}'");

            // Поиск строк по подстроке
            Console.Write("Введите подстроку для поиска: ");
            string substring = Console.ReadLine();

            Console.WriteLine($"Строки, содержащие '{substring}':");
            for (int i = 0; i < strings.Length; i++)
            {
                if (ContainsSubstring(strings[i], substring))
                {
                    Console.WriteLine($"  {strings[i]}");
                }
            }

            // Поиск индекса первой строки
            Console.Write("Введите строку для поиска индекса: ");
            string searchString = Console.ReadLine();

            int index = -1;
            for (int i = 0; i < strings.Length; i++)
            {
                if (strings[i] == searchString)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                Console.WriteLine($"Индекс первого вхождения: {index}");
            }
            else
            {
                Console.WriteLine("Строка не найдена");
            }
        }

        static bool ContainsSubstring(string str, string substring)
        {
            if (substring.Length > str.Length) return false;

            for (int i = 0; i <= str.Length - substring.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < substring.Length; j++)
                {
                    if (str[i + j] != substring[j])
                    {
                        found = false;
                        break;
                    }
                }
                if (found) return true;
            }
            return false;
        }
    }
}
