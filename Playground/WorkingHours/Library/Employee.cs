namespace WorkingHours.Library;

public class Employee
{
    internal string Name { get; set; }
    private decimal ShiftDuration { get; set; }
    private decimal BrakeDuration { get; set; }
    private decimal Wage { get; set; }
    private decimal RequiredTime { get; set; }

    internal Employee(string name, decimal shiftDuration, decimal brakeDuration, decimal wage, decimal requiredTime)
    {
        Name = name;
        ShiftDuration = shiftDuration;
        BrakeDuration = brakeDuration;
        Wage = wage;
        RequiredTime = requiredTime;
    }

    internal decimal WorkingTime()
    {
        return ShiftDuration + BrakeDuration;
    }
    private decimal PaidEarnings()
    {
        return ShiftDuration * Wage;
    }

    internal decimal TimeBalance()
    {
        return ShiftDuration - RequiredTime;
    }

    internal void DisplayEmployee()
    {
        Console.WriteLine($"Employee Name: {Name}, Shift duration: {ShiftDuration}, Brake time: {BrakeDuration}, Wage: {Wage}, Required time: {RequiredTime}");
    }
}