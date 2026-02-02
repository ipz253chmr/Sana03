using System;
using System.Text;

namespace Arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введіть кількість елементів масиву (N): ");
            int n = int.Parse(Console.ReadLine());

            double[] array = new double[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Введіть елемент {i}: ");
                array[i] = double.Parse(Console.ReadLine());
            }

            MyArray myArrayProcessor = new MyArray();

            Console.WriteLine($"Сума від'ємних елементів: {myArrayProcessor.SumNegative(array)}");
            Console.WriteLine($"Мінімальний елемент: {myArrayProcessor.MinElement(array)}");
            Console.WriteLine($"Індекс максимального елемента: {myArrayProcessor.MaxElementIndex(array)}");
            Console.WriteLine($"Максимальний за модулем елемент: {myArrayProcessor.MaxAbsElement(array)}");
            Console.WriteLine($"Сума індексів додатних елементів: {myArrayProcessor.SumIndicesPositive(array)}");
            Console.WriteLine($"Кількість цілих чисел: {myArrayProcessor.CountIntegers(array)}");
        }
    }
}