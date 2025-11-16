namespace EmployeeExercise.Models;

public sealed class FullTimeEmployee : Employee
{
    private readonly double _monthlySalary;

    public override double Salary => _monthlySalary;

    public FullTimeEmployee(string name, int employeeId, double monthlySalary)
        : base(name, employeeId)
    {
        if (monthlySalary < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(monthlySalary), "Monthly salary cannot be negative.");
        }

        _monthlySalary = monthlySalary;
    }

    public override void CalculateSalary()
    {
        Console.WriteLine($"{Name}'s monthly salary is: {_monthlySalary:C2}");
    }
}
