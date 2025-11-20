namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            calc.PrintWelcome();
            Console.WriteLine("Addition: " + calc.Add(5, 7));
            Console.WriteLine("Multiplication: " + calc.Multiply(5, 3));
            Console.WriteLine("Multiplication with default: " + calc.Multiply(5));

        }
    }
}
