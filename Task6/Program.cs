namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter marks: ");
            bool isMarksValid = int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total: ");
            bool isTotalValid = int.TryParse(Console.ReadLine(), out int total);

            if (!isMarksValid || !isTotalValid)
            {
                Console.WriteLine("Invalid input. Please enter integer values only.");
                return;
            }

            if (total == 0)
            {
                Console.WriteLine("Total cannot be zero.");
                return;
            }

       
            double percentage = (double)marks / total * 100;

       
            Console.WriteLine($"\nPercentage = {percentage:F2}%");
        }
    }
}