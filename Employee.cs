using System;

namespace Lab6
{
    public interface IEmployeeInfo
    {
        string GetInfo();
    }

    public abstract class Employee : IEmployeeInfo
    {
        public string Name { get; }
        public decimal Salary { get; }
        public IBank Bank { get; private set; }
        public decimal Commission => Bank.Fee(Salary);
        public decimal Transfer => Salary - Commission;

        protected Employee(string name, decimal salary, IBank bank)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Введите ФИО.");
            if (salary < 0 || decimal.Round(salary, 2) != salary)
                throw new ArgumentException("Укажите неотрицательный оклад с точностью до копеек.");
            Name = name.Trim();
            Salary = salary;
            ChangeBank(bank);
        }

        public void ChangeBank(IBank bank)
        {
            Bank = bank ?? throw new ArgumentNullException(nameof(bank));
        }

        public abstract string GetInfo();
    }

    public sealed class Technician : Employee
    {
        public Technician(string name, decimal salary, IBank bank) : base(name, salary, bank) { }
        public override string GetInfo() => "Лаборант";
    }

    public sealed class Researcher : Employee
    {
        public Researcher(string name, decimal salary, IBank bank) : base(name, salary, bank) { }
        public override string GetInfo() => "Научный сотрудник";
    }

    public sealed class Engineer : Employee
    {
        public Engineer(string name, decimal salary, IBank bank) : base(name, salary, bank) { }
        public override string GetInfo() => "Инженер";
    }
}
