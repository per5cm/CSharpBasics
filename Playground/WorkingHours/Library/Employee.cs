namespace WorkingHours.Library;

public class Employee
{
    private string Name { get; set; }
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

    private decimal WorkingTime()
    {
        return ShiftDuration + BrakeDuration;
    }
    private decimal PaidEarnings()
    {
        return (Wage / 60) * ShiftDuration;
    }

    internal decimal TimeBalance()
    {
        return ShiftDuration - RequiredTime - BrakeDuration;
    }

    internal string DisplayEmployee()
    {
        return $"Employee Name: {Name}, Shift: {ShiftDuration} min., Brake: {BrakeDuration} min., Wage: €{Wage:F2}/Hr, Required worktime: {RequiredTime} min., Working Balance: {WorkingTime():F2} min., Earnings: €{PaidEarnings():F2}, Overtime:{TimeBalance()} min.";
    }
}