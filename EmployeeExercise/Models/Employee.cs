namespace EmployeeExercise.Models;

public abstract class Employee
{
    public string Name { get; }
    public int EmployeeId { get; }

    // Each concrete employee type must provide its own salary calculation.
    public abstract double Salary { get; }

    protected Employee(string name, int employeeId)
    {
        Name = name;
        EmployeeId = employeeId;
    }

    /// <summary>
    /// Calculates and displays the salary details for this employee.
    /// </summary>
    public abstract void CalculateSalary();

    /// <summary>
    /// Displays basic information about the employee.
    /// </summary>
    public void DisplayInfo()
    {
        Console.WriteLine($"Employee: {Name} (ID: {EmployeeId})");
    }
}
