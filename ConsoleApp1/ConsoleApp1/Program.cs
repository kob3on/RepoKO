using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void PrintArray(int[] array)
        {
            foreach (int element in array)
            {
                Console.Write(element + ", ");
            }

            Console.WriteLine();
        }

        static void ChangeArray(int[] array, int k)
        {
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = ((array[i] + k) % 10 + 10) % 10;
            }
        }

        static int SumArray(int[] array)
        {
            int sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i] % 10;
            }

            return sum;
        }

        static void SwapElements(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i += 2)
            {
                int temp = array[i];
                array[i] = array[i + 1];
                array[i + 1] = temp;
            }
        }

        static void Main()
        {
            Console.Write("Введите положительное число n: ");
            ulong n = ulong.Parse(Console.ReadLine());

            int count = 0;
            ulong temp = n;

            while (temp > 0)
            {
                count++;
                temp /= 10;
            }

            int[] array = new int[count];

            for (int i = 0; i < count; i++)
            {
                array[i] = (int)(n % 10);
                n /= 10;
            }

            Console.WriteLine("\nИсходный массив:");
            PrintArray(array);

            Console.Write("\nВведите k: ");
            int k = int.Parse(Console.ReadLine());

            ChangeArray(array, k);

            Console.WriteLine("Массив после изменения:");
            PrintArray(array);

            int sum = SumArray(array);

            Console.WriteLine("Сумма элементов по модулю 10: " + sum);

            SwapElements(array);

            Console.WriteLine("Массив после перестановки:");
            PrintArray(array);
        }
    }
}