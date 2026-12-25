namespace WorkingHours.Library;

public class WorkingSheet
{
    private readonly List<Employee> _employees = new()
    {
        new Employee(name: "John", shiftDuration: 10, brakeDuration: 2, wage: 15, requiredTime: 480),
        new Employee(name: "Jane", shiftDuration: 560, brakeDuration: 30, wage: 24, requiredTime: 480)
    };
    
    internal void Run()
    {
        foreach (var employee in _employees)
        {
            employee.TimeBalance();
            Console.WriteLine(employee.DisplayEmployee());
        }
    }
}