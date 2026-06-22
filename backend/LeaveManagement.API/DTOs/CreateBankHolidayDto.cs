namespace LeaveManagement.API.DTOs;

public class CreateBankHolidayDto
{
    public DateTime HolidayDate { get; set; }

    public string HolidayName { get; set; } = string.Empty;

    public int Year { get; set; }
}
