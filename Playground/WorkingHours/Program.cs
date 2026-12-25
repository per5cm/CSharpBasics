using WorkingHours.Library;

namespace WorkingHours
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var sheet = new WorkingSheet();
            
            sheet.Run();
        }
    }
}