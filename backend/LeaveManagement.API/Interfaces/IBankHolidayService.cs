using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IBankHolidayService
{
    Task<IEnumerable<BankHolidayDto>> GetAllAsync();

    Task<BankHolidayDto> CreateAsync(
        CreateBankHolidayDto dto);

    Task<BankHolidayDto> UpdateAsync(
        int id,
        CreateBankHolidayDto dto);

    Task DeleteAsync(int id);
}
