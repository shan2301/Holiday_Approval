namespace LeaveManagement.API.Models;

public class BankHoliday
{
    public int Id { get; set; }

    public DateTime HolidayDate { get; set; }

    public string HolidayName { get; set; } = string.Empty;

    public int Year { get; set; }
}
