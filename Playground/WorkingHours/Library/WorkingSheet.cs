namespace WorkingHours.Library;

public class WorkingSheet
{
    internal static void Run()
    {
        Employee employee1 = new(name: "John", shiftDuration: 510, brakeDuration: 30, wage: 15, requiredTime: 480);

        Console.WriteLine(employee1.DisplayEmployee());
    }
    
}