using System;

namespace Arrays
{
    class MyArray
    {
        public double SumNegative(double[] arr)
        {
            double sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < 0)
                    sum += arr[i];
            }
            return sum;
        }

        public double MinElement(double[] arr)
        {
            double min = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                    min = arr[i];
            }
            return min;
        }

        public int MaxElementIndex(double[] arr)
        {
            int maxIndex = 0;
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > arr[maxIndex])
                    maxIndex = i;
            }
            return maxIndex;
        }

        public double MaxAbsElement(double[] arr)
        {
            double maxAbs = Math.Abs(arr[0]);
            for (int i = 1; i < arr.Length; i++)
            {
                if (Math.Abs(arr[i]) > maxAbs)
                    maxAbs = Math.Abs(arr[i]);
            }
            return maxAbs;
        }

        public int SumIndicesPositive(double[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0)
                    sum += i;
            }
            return sum;
        }

        public int CountIntegers(double[] arr)
        {
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 1 == 0)
                    count++;
            }
            return count;
        }
    }
}