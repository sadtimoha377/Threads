using System.Threading;

namespace Threads
{
    internal class Program
    {
        static void PrintNumbers(object param)
        {
            int[] data = (int[])param;

            int start = data[0];
            int end = data[1];

            for (int i = start; i <= end; i++)
            {
                Console.WriteLine(i);
                Thread.Sleep(100);
            }
        }

        static void Main(string[] args)
        {
            // Task 2 - user sets range

            Console.Write("Start: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("End: ");
            int end = int.Parse(Console.ReadLine());

            int[] range = { start, end };

            // Task 3 - multiple threads

            Console.Write("Threads count: ");
            int count = int.Parse(Console.ReadLine());

            int part = (end - start + 1) / count;

            Thread[] threads = new Thread[count];

            for (int i = 0; i < count; i++)
            {
                int threadStart = start + i * part;

                int threadEnd;

                if (i == count - 1)
                {
                    threadEnd = end;
                }
                else
                {
                    threadEnd = threadStart + part - 1;
                }

                int[] data = { threadStart, threadEnd };

                threads[i] = new Thread(PrintNumbers);

                threads[i].Start(data);
            }

            foreach (Thread thread in threads)
            {
                thread.Join();
            }
        }
    }
}