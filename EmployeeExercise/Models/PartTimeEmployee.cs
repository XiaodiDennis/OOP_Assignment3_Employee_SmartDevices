namespace EmployeeExercise.Models;

public sealed class PartTimeEmployee : Employee
{
    private readonly double _hoursWorked;
    private readonly double _hourlyRate;

    public override double Salary => _hoursWorked * _hourlyRate;

    public PartTimeEmployee(string name, int employeeId, double hoursWorked, double hourlyRate)
        : base(name, employeeId)
    {
        if (hoursWorked < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(hoursWorked), "Hours worked cannot be negative.");
        }

        if (hourlyRate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(hourlyRate), "Hourly rate cannot be negative.");
        }

        _hoursWorked = hoursWorked;
        _hourlyRate = hourlyRate;
    }

    public override void CalculateSalary()
    {
        Console.WriteLine($"{Name}'s total salary based on hours worked is: {Salary:C2}");
    }
}
