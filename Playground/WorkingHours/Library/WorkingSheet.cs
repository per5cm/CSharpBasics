namespace WorkingHours.Library;

public class WorkingSheet
{
    private readonly List<Employee> _employees = new()
    {
        new Employee(name: "John", shiftDuration: 510, brakeDuration: 30, wage: 15, requiredTime: 480),
        new Employee(name: "Jane", shiftDuration: 510, brakeDuration: 30, wage: 15, requiredTime: 480)
    };
    
    internal void Run()
    {
        foreach (var employee in _employees)
        {
            Console.WriteLine(employee.DisplayEmployee());
        }
    }
}