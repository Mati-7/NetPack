namespace P00_BubbleSortLib
{
    public class BubbleSorter
    {
        public static void Run(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Enter the numbers to be sorted as parameters, e.g.: GlownaApp.exe 5 2 9 1");
                return;
            }

            int[] numbers;
            try
            {
                numbers = Array.ConvertAll(args, int.Parse);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: All arguments must be integers!");
                return;
            }

            if (numbers == null || numbers.Length == 0)
            {
                Console.WriteLine("The table is empty.");
                return;
            }

            Console.WriteLine("Table before sorting:");
            PrintArray(numbers);

            Sort(numbers);

            Console.WriteLine("\nTable after sorting:");
            PrintArray(numbers);
        }

        public static void Sort(int[] array)
        {
            int n = array.Length;
            bool swapped;
            do
            {
                swapped = false;
                for (int i = 0; i < n - 1; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        (array[i], array[i + 1]) = (array[i + 1], array[i]);
                        swapped = true;
                    }
                }
                n--;
            }
            while (swapped);
        }

        public static void PrintArray(int[] array)
        {
            Console.WriteLine(string.Join(", ", array));
        }
    }
}
