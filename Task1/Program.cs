namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
     Student s1 = new Student();
            s1.name = "Ram";
            s1.age = 21;
            s1.faculty = "Computer science";

            Student s2 = new Student();
            s2.name = "sita";
            s2.age = 21;
            s2.faculty = "Management";

            Console.WriteLine("Student 1: " + s1.name + ", " + s1.age + ", " + s1.faculty);
            Console.WriteLine("Student 2: " + s2.name + ", " + s2.age + ", " + s2.faculty);
            Console.WriteLine("College: " + Student.collage);
        }
    }
}
