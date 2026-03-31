
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace mainTask
{
    internal static class Program
    {
        static object locker = new Object();
        const int a = 8;
        const int b = 8;

        static int[,] workingProgress = {{ 0, 0, 0, 0, 0, 0, 0, 0 },
                                         { 0, 0, 0, 0, 0, 0, 0, 0 },
                                         { 0, 0, 0, 0, 0, 0, 0, 0 },
                                         { 0, 0, 0, 0, 0, 0, 0, 0 },
                                         { 0, 0, 0, 0, 0, 0, 0, 0 },
                                         { 0, 0, 0, 0, 0, 0, 0, 0 },
                                         { 0, 0, 0, 0, 0, 0, 0, 0 },
                                         { 0, 0, 0, 0, 0, 0, 0, 0 }};

        public static void doGardener1()
        {

            for (int i = 0; i < b; i++)
            {
                for (int j = 0; j < a; j++)
                {
                    lock (locker)
                    {
                        if (workingProgress[i, j] == 0)
                        {
                            workingProgress[i, j] = 1;
                            printPlot();
                            Console.WriteLine();
                        }
                    }

                    Thread.Sleep(1);
                }
            }

        }
        public static void doGardener2()
        {

            for (int i = a - 1; i > -1; i--)
            {
                for (int j = b - 1; j > -1; j--)
                {
                    lock (locker)
                    {
                        if (workingProgress[j, i] == 0)
                        {
                            workingProgress[j, i] = 2;
                            printPlot();
                            Console.WriteLine();
                        }
                    }

                    Thread.Sleep(1);
                }
            }

        }
        public static void printPlot()
        {
            Console.WriteLine("Прогресс работы");
            for (int i = 0; i < b; i++)
            {
                for (int j = 0; j < a; j++)
                {
                    Console.Write(workingProgress[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {

            ThreadStart threadStart1 = new ThreadStart(doGardener1);
            ThreadStart threadStart2 = new ThreadStart(doGardener2);
            Thread thread1 = new Thread(threadStart1);
            Thread thread2 = new Thread(threadStart2);
            thread1.Start();
            thread2.Start();




        }
    }
}
