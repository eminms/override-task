namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Developer("Aysel", 2000, 500);
            Employee e2 = new Manager("Elvin", 3000, 700);

            Console.WriteLine($"{e1.Name}: {e1.GetTotalSalary()}");
            Console.WriteLine($"{e2.Name}: {e2.GetTotalSalary()}");
        }
    }
}
