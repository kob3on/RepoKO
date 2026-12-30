using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void PrintArray(int[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write($"{array[i, j],5}");
                }

                Console.WriteLine();
            }
        }

        static bool FindElement(int[,] array, int number, out int row, out int column)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] > number)
                    {
                        row = i;
                        column = j;
                        return true;
                    }
                }
            }

            row = -1;
            column = -1;
            return false;
        }

        static double[] AverageColumns(int[,] array)
        {
            int rows = array.GetLength(0);
            int columns = array.GetLength(1);

            double[] averages = new double[columns];

            for (int j = 0; j < columns; j++)
            {
                int sum = 0;

                for (int i = 0; i < rows; i++)
                {
                    sum += array[i, j];
                }

                averages[j] = (double)sum / rows;
            }

            return averages;
        }

        static void Main()
        {
            Console.Write("Введите количество строк m (от 5 до 20): ");
            int m = int.Parse(Console.ReadLine());

            Console.Write("Введите количество столбцов n (от 5 до 20): ");
            int n = int.Parse(Console.ReadLine());

            if (m < 5 || m > 20 || n < 5 || n > 20)
            {
                Console.WriteLine("Размеры должны быть от 5 до 20.");
                return;
            }

            int[,] array = new int[m, n];

            Random random = new Random();

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    array[i, j] = random.Next(0, 100);
                }
            }

            Console.WriteLine("\nИсходный массив:");
            PrintArray(array);

            Console.Write("\nВведите число для поиска элементов больше него: ");
            int number = int.Parse(Console.ReadLine());

            int row, column;

            if (FindElement(array, number, out row, out column))
            {
                Console.WriteLine("Такой элемент найден!");
                Console.WriteLine("Индекс строки: " + row);
                Console.WriteLine("Индекс столбца: " + column);
                Console.WriteLine("Значение элемента: " + array[row, column]);
            }
            else
            {
                Console.WriteLine("Элементов больше заданного числа нет.");
            }

            double[] averages = AverageColumns(array);

            Console.WriteLine("\nСредние арифметические столбцов:");

            for (int j = 0; j < averages.Length; j++)
            {
                Console.WriteLine("Столбец " + j + ": " + averages[j].ToString("F2"));
            }
        }
    }
}