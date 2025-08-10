namespace P01_AdderLib
{
    public class Adder
    {
        public static void Run(string[] args)
        {
            int a = int.Parse(args[0]);
            int b = int.Parse(args[1]);
            int suma = a + b;

            Console.WriteLine($"Sum {a} + {b} = {suma}");
        }
    }
}
