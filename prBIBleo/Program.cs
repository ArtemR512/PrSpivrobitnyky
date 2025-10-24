using System;
using System.Collections.Generic;

namespace KolhozVersion
{
    interface IReportable
    {
        void GenerateReport();
    }

    class Employee
    {
        public string Name;
        public double Salary;

        public Employee(string n, double s)
        {
            Name = n;
            Salary = s;
        }

        public virtual double CalculateBonus()
        {
            return 0;
        }
    }

    class Manager : Employee, IReportable
    {
        public Manager(string n, double s) : base(n, s) { }

        public override double CalculateBonus()
        {
            return Salary * 0.2;
        }

        public void GenerateReport()
        {
            Console.WriteLine("Менеджер " + Name + " робить звіт. Зарплата " + Salary + " бонус " + CalculateBonus() + " грн");
        }
    }

    class Developer : Employee
    {
        public Developer(string n, double s) : base(n, s) { }

        public override double CalculateBonus()
        {
            return Salary * 0.1;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Employee> list = new List<Employee>();
            list.Add(new Manager("Олег", 20000));
            list.Add(new Developer("Іра", 15000));
            list.Add(new Developer("Максим", 18000));
            list.Add(new Manager("Натая", 25000));

            Console.WriteLine("Список працівників :\n");

            foreach (Employee emp in list)
            {
                Console.WriteLine(emp.Name + " отримує " + emp.Salary + " грн, бонус " + emp.CalculateBonus() + " грн");

                if (emp is IReportable)
                {
                    ((IReportable)emp).GenerateReport();
                }

                Console.WriteLine();
            }
        }
    }
}
