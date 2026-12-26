namespace WorkingHours.Library;

public class Employee
{
    private string Name { get; set; }
    private decimal ShiftDuration { get; set; }
    private decimal BrakeDuration { get; set; }
    private decimal Wage { get; set; }
    private decimal RequiredTime { get; set; }
    private bool HasOvertime => TimeBalance() > 0;

    internal Employee(string name, decimal shiftDuration, decimal brakeDuration, decimal wage, decimal requiredTime)
    {
        Name = name;
        ShiftDuration = shiftDuration;
        BrakeDuration = brakeDuration;
        Wage = wage;
        RequiredTime = requiredTime;
    }

    private string TimeConverter()
    {
        var convertedTime = ShiftDuration - BrakeDuration;
        var convertHours = Math.Round(convertedTime / 60);
        var convertMinutes = convertedTime % 60;
        return $"{convertHours}Hrs, {convertMinutes}min.";
    }
    
    private decimal PaidEarnings()
    {
        return (Wage / 60) * (ShiftDuration - BrakeDuration);
    }

    internal decimal TimeBalance()
    {
        return ShiftDuration - RequiredTime - BrakeDuration;
    }

    internal string DisplayEmployee()
    {
        return $"Employee Name: {Name}, Shift: {TimeConverter()}, Brake: {BrakeDuration} min., Wage: €{Wage:F2}/Hr, Required worktime: {RequiredTime} min., Earnings: €{PaidEarnings():F2}, Overtime: {TimeBalance()} Hrs/min. - {HasOvertime}";
    }
}