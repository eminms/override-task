namespace ConsoleApp8
{
    internal class Employee
    {
        public string Name;
        public decimal BaseSalary;
        public Employee(string name, decimal baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }
        public virtual decimal GetTotalSalary()
        {
            return BaseSalary;
        }
    }
}
