using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ПР15
{
    internal class Program
    {
        // Файловые переменные
        static StreamWriter writer;
        static StreamReader reader;

        // Подпрограмма записи чисел в файл
        static void WriteNumbersToFile(string path, int n)
        {
            writer = new StreamWriter(path, false);
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                writer.WriteLine(rnd.Next(-10, 15)); // [-10; 14]
            }
            writer.Close();
        }

        // Подпрограмма чтения чисел из файла
        static void ReadNumbersFromFile(string path, List<int> numbers)
        {
            reader = new StreamReader(path);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                numbers.Add(int.Parse(line));
            }
            reader.Close();
        }

        // Обработка ошибок времени выполнения
        static void HandleError(Exception ex)
        {
            if (ex is FileNotFoundException)
                Console.WriteLine("Ошибка: файл не найден. " + ex.Message);
            else if (ex is FormatException)
                Console.WriteLine("Ошибка: неверный формат данных в файле. " + ex.Message);
            else if (ex is IOException)
                Console.WriteLine("Ошибка ввода-вывода при работе с файлом. " + ex.Message);
            else
                Console.WriteLine("Неизвестная ошибка: " + ex.Message);
        }

        static void Main()
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine("Здравствуйте!");
            string path = "numbers.txt";

            try
            {
                int n;
                Console.Write("Введите количество чисел n: ");
                while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                {
                    Console.Write("Ошибка: введите натуральное число n: ");
                }

                WriteNumbersToFile(path, n);

                List<int> numbers = new List<int>();
                ReadNumbersFromFile(path, numbers);

                numbers.Sort();

                Console.WriteLine("Содержимое файла по возрастанию:");
                foreach (int x in numbers)
                {
                    Console.Write(x + " ");
                }
                Console.WriteLine();

                double sum = 0;
                foreach (int x in numbers)
                {
                    sum += x;
                }
                double average = sum / numbers.Count;
                Console.WriteLine("Среднее значение: " + average.ToString("F2"));
            }
            catch (FileNotFoundException ex)
            {
                HandleError(ex);
            }
            catch (FormatException ex)
            {
                HandleError(ex);
            }
            catch (IOException ex)
            {
                HandleError(ex);
            }
            catch (Exception ex) // базовый класс
            {
                HandleError(ex);
            }
        }
    }
}