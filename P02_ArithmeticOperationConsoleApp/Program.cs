using System.Diagnostics;
using P02_ArithmeticOperationConsoleApp.Operations;

namespace P02_ArithmeticOperationConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            int multiplierOfTheNumberOfOperationsPerformed;

            try
            {
                multiplierOfTheNumberOfOperationsPerformed = int.Parse(args[0]);
            }
            catch
            {
                multiplierOfTheNumberOfOperationsPerformed = 1;
            }

            for (int i = 0; i < multiplierOfTheNumberOfOperationsPerformed; i++)
            {
                int bloksNumber = 5;
                ArithmeticBlock1();
                if (bloksNumber >= 2)
                {
                    ArithmeticBlock2();
                }
                if (bloksNumber >= 3)
                {
                    ArithmeticBlock3();
                }
                if (bloksNumber >= 4)
                {
                    ArithmeticBlock4();
                }
                if (bloksNumber >= 5)
                {
                    ArithmeticBlock5();
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Execution time console app: {stopwatch.ElapsedMilliseconds} ms");
            SaveTimeToFile($"Operation multiplier: {multiplierOfTheNumberOfOperationsPerformed}, execution time: {stopwatch.ElapsedMilliseconds} ms");
        }

        static void SaveTimeToFile(string line)
        {
            string filePath = "execution_time.txt";
            using (StreamWriter sw = new StreamWriter(filePath, append: true))
            {
                sw.WriteLine(line);
            }
        }

        static void ArithmeticBlock1()
        {
            Console.WriteLine("Arithmetic Block 1");
            int a = 1;
            int b = 1;
            int sum;

            for (int i = 0; i < 10000000; i++)
            {
                sum = Add.AddNumbers(a, b);
                a = b;
                b = sum;
            }
        }

        static void ArithmeticBlock2()
        {
            Console.WriteLine("Arithmetic Block 2");
            int a = 1000000;
            int b = 5;
            for (int i = 0; i < 10000000; i++)
            {
                a = Subtract.SubtractNumbers(a, b);
                a = b;
                b++;
            }
        }

        static void ArithmeticBlock3()
        {
            Console.WriteLine("Arithmetic Block 3");
            int a = 2;
            int b = 2;
            for (int i = 0; i < 10000000; i++)
            {
                a = Multiply.MultiplyNumbers(a, b);
                a = b;
                b++;
            }
        }
        static void ArithmeticBlock4()
        {
            Console.WriteLine("Arithmetic Block 4");
            int a = 1000000;
            int b = 5;
            for (int i = 0; i < 10000000; i++)
            {
                Divide.DivideNumbers(a, b);
                a++;
                b++;
            }
        }

        static void ArithmeticBlock5()
        {
            Console.WriteLine("Arithmetic Block 5");
            int a = 100;
            int b = 200;
            for (int i = 0; i < 10000000; i++)
            {
                Subtract.SubtractNumbers(a, b);
                Add.AddNumbers(a, b);
                Divide.DivideNumbers(a, b);
                Multiply.MultiplyNumbers(a, b);
                a++;
                b++;
            }
        }
    }
}
