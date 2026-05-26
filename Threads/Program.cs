using System.Threading;

namespace Threads
{
    internal class Program
    {
        static int[] numbers = new int[10000];

        static int min;
        static int max;
        static double average;

        static void FindMin()
        {
            min = numbers.Min();

            Console.WriteLine($"Min: {min}");
        }

        static void FindMax()
        {
            max = numbers.Max();

            Console.WriteLine($"Max: {max}");
        }

        static void FindAverage()
        {
            average = numbers.Average();

            Console.WriteLine($"Average: {average}");
        }

        // Task 5 - save data to file

        static void SaveToFile()
        {
            using StreamWriter writer = new("result.txt");

            writer.WriteLine("Numbers:");

            foreach (int number in numbers)
            {
                writer.Write(number + " ");
            }

            writer.WriteLine();
            writer.WriteLine($"Min: {min}");
            writer.WriteLine($"Max: {max}");
            writer.WriteLine($"Average: {average}");
        }

        static void Main(string[] args)
        {
            Random random = new();

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 1000);
            }

            Thread minThread = new(FindMin);
            Thread maxThread = new(FindMax);
            Thread avgThread = new(FindAverage);

            minThread.Start();
            maxThread.Start();
            avgThread.Start();

            minThread.Join();
            maxThread.Join();
            avgThread.Join();

            Thread saveThread = new(SaveToFile);

            saveThread.Start();

            saveThread.Join();

            Console.WriteLine("Data saved to file");
        }
    }
}