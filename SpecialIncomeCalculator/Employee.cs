using System;

namespace SpecialIncomeCalculator
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public decimal BaseIncome { get; set; }

        public Employee(string name, string id, decimal baseIncome)
        {
            Name = name;
            Id = id;
            BaseIncome = baseIncome;
        }

        public abstract decimal CalculateSpecialIncome();
    }

    public class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(string name, string id, decimal salary) 
            : base(name, id, salary)
        {
        }

        public override decimal CalculateSpecialIncome()
        {
            return BaseIncome * 1.2m;
        }
    }

    public class PartTimeEmployee : Employee
    {
        public PartTimeEmployee(string name, string id, decimal dailyWage) 
            : base(name, id, dailyWage)
        {
        }

        public override decimal CalculateSpecialIncome()
        {
            return BaseIncome * 5m;
        }
    }
}
