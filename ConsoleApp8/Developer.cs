namespace ConsoleApp8
{
    internal class Developer : Employee
    {
        public decimal TeamBonus;
        public Developer(string name, decimal baseSalary, decimal teamBonus) : base(name, baseSalary)
        {
            TeamBonus = teamBonus;
        }

        public override decimal GetTotalSalary()
        {
            return base.GetTotalSalary() + TeamBonus;
        }
    }

}
