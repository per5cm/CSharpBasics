namespace WorkingHours.Library;

public class Employee
{
    internal string Name { get; set; }
    private decimal Shift { get; set; }
    internal decimal Brake { get; set; }
    private decimal Wage { get; set; }
    internal decimal RequiredTime { get; set; }

    internal Employee(string name, decimal shift, decimal brake, decimal wage, decimal requiredTime)
    {
        Name = name;
        Shift = shift;
        Brake = brake;
        Wage = wage;
        RequiredTime = requiredTime;
    }

    private decimal Earnings()
    {
        return Shift * Wage;
    }
}