namespace LeaveManagement.API.DTOs;

public class BankHolidayDto
{
    public int Id { get; set; }

    public DateTime HolidayDate { get; set; }

    public string HolidayName { get; set; } = string.Empty;

    public int Year { get; set; }
}
