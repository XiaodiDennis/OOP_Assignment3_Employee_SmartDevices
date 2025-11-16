namespace EmployeeExercise;

using EmployeeExercise.Models;

internal static class Program
{
    private static void Main()
    {
        List<Employee> employees =
        [
            new FullTimeEmployee(name: "Alice", employeeId: 1, monthlySalary: 3000.0),
            new FullTimeEmployee(name: "Charlie", employeeId: 2, monthlySalary: 4200.0),
            new PartTimeEmployee(name: "Bob", employeeId: 3, hoursWorked: 80, hourlyRate: 12.5),
            new PartTimeEmployee(name: "Diana", employeeId: 4, hoursWorked: 45, hourlyRate: 15.0)
        ];

        foreach (var employee in employees)
        {
            employee.DisplayInfo();
            employee.CalculateSalary();
            Console.WriteLine();
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
