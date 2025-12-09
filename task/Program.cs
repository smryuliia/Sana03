using System;
class Task1
{
    class MyArray
    {
        private double[] arr;

        public MyArray(int n)
        {
            arr = new double[n];
            Console.WriteLine($"Введіть {n} дійсних чисел:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Елемент [{i}]: ");
                arr[i] = double.Parse(Console.ReadLine()!);
            }
        }

        public double SumNegative()
        {
            double sum = 0;
            foreach (double x in arr)
                if (x < 0) sum += x;
            return sum;
        }

        public double MinElement()
        {
            double min = arr[0];
            for (int i = 1; i < arr.Length; i++)
                if (arr[i] < min) min = arr[i];
            return min;
        }

        public int IndexOfMax()
        {
            int idx = 0;
            double max = arr[0];
            for (int i = 1; i < arr.Length; i++)
                if (arr[i] > max)
                {
                    max = arr[i];
                    idx = i;
                }
            return idx;
        }

        public double MaxByAbs()
        {
            double maxAbs = Math.Abs(arr[0]);
            double result = arr[0];
            foreach (double x in arr)
            {
                double abs = Math.Abs(x);
                if (abs > maxAbs)
                {
                    maxAbs = abs;
                    result = x;
                }
            }
            return result;
        }

        public int SumPositiveIndices()
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] > 0) sum += i;
            return sum;
        }

        public int CountIntegers()
        {
            int cnt = 0;
            foreach (double x in arr)
                if (Math.Floor(x) == x) cnt++;
            return cnt;
        }

        public void Print()
        {
            Console.Write("Масив: ");
            foreach (double x in arr)
                Console.Write(x + " ");
            Console.WriteLine();
        }

    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введіть кількість елементів N: ");
        int n = int.Parse(Console.ReadLine());
        MyArray array = new MyArray(n);
        Console.WriteLine("Результати:\n");
        array.Print();
        Console.WriteLine($"1. Сума від’ємних елементів: {array.SumNegative()}");
        Console.WriteLine($"2. Мінімальний елемент: {array.MinElement()}");
        Console.WriteLine($"3. Індекс максимального елемента: {array.IndexOfMax()}");
        Console.WriteLine($"4. Максимальний за модулем: {array.MaxByAbs()}");
        Console.WriteLine($"5. Сума індексів додатних елементів: {array.SumPositiveIndices()}");
        Console.WriteLine($"6. Кількість цілих чисел: {array.CountIntegers()}");
        Console.WriteLine("Натисніть будь-яку клавішу.\n");
        Console.ReadKey();
    }
}
