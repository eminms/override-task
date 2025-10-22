
namespace ConsoleApp8
{
    internal class Manager : Employee
    {
        public decimal ProjectBonus;
        public Manager(string name, decimal baseSalary, decimal projectBonus) : base(name, baseSalary)
        {
            ProjectBonus = projectBonus;
        }
        public override decimal GetTotalSalary()
        {
            return base.GetTotalSalary() + ProjectBonus;
        }
    }
}
