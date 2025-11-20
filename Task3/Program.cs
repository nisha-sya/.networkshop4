namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParameterDemo p = new ParameterDemo();

            // ref
            int num = 20;
            p.Increase(ref num);
            Console.WriteLine("After Increase: " + num);

            // out
            p.GetFullName(out string fullName);
            Console.WriteLine("Full Name: " + fullName);

            // params
            Console.WriteLine("Sum: " + p.SumAll(1, 2, 3, 4, 5));

        }
    }
}
