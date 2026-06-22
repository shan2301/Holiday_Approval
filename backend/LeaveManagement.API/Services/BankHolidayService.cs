using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class BankHolidayService : IBankHolidayService
{
    private readonly IGenericRepository<BankHoliday>
        _repository;

    private readonly IAuditService _auditService;

    public BankHolidayService(
        IGenericRepository<BankHoliday> repository,
        IAuditService auditService)
    {
        _repository = repository;
        _auditService = auditService;
    }

    public async Task<IEnumerable<BankHolidayDto>>
        GetAllAsync()
    {
        var holidays =
            await _repository.GetAllAsync();

        return holidays
            .OrderBy(x => x.HolidayDate)
            .Select(MapToDto);
    }

    public async Task<BankHolidayDto> CreateAsync(
        CreateBankHolidayDto dto)
    {
        var name = dto.HolidayName.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new Exception(
                "Holiday name is required");

        var holidayDate = dto.HolidayDate.Date;

        var duplicate =
            await _repository.FindAsync(
                x => x.HolidayDate == holidayDate);

        if (duplicate != null)
            throw new Exception(
                "A bank holiday already exists on this date");

        var holiday = new BankHoliday
        {
            HolidayDate = holidayDate,
            HolidayName = name,
            Year = holidayDate.Year
        };

        await _repository.AddAsync(holiday);
        await _repository.SaveAsync();

        await _auditService.LogAsync(
            AuditActions.BankHolidayCreated,
            nameof(BankHoliday),
            holiday.Id,
            $"Created bank holiday {holiday.HolidayName} on {holiday.HolidayDate:yyyy-MM-dd}");

        return MapToDto(holiday);
    }

    public async Task<BankHolidayDto> UpdateAsync(
        int id,
        CreateBankHolidayDto dto)
    {
        var holiday =
            await _repository.GetByIdAsync(id)
            ?? throw new Exception(
                "Bank holiday not found");

        var name = dto.HolidayName.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new Exception(
                "Holiday name is required");

        var holidayDate = dto.HolidayDate.Date;

        var duplicate =
            await _repository.FindAsync(
                x => x.HolidayDate == holidayDate
                    && x.Id != id);

        if (duplicate != null)
            throw new Exception(
                "A bank holiday already exists on this date");

        holiday.HolidayDate = holidayDate;
        holiday.HolidayName = name;
        holiday.Year = holidayDate.Year;

        _repository.Update(holiday);
        await _repository.SaveAsync();

        await _auditService.LogAsync(
            AuditActions.BankHolidayUpdated,
            nameof(BankHoliday),
            holiday.Id,
            $"Updated bank holiday {holiday.HolidayName}");

        return MapToDto(holiday);
    }

    public async Task DeleteAsync(int id)
    {
        var holiday =
            await _repository.GetByIdAsync(id)
            ?? throw new Exception(
                "Bank holiday not found");

        _repository.Delete(holiday);
        await _repository.SaveAsync();

        await _auditService.LogAsync(
            AuditActions.BankHolidayDeleted,
            nameof(BankHoliday),
            id,
            $"Deleted bank holiday {holiday.HolidayName}");
    }

    private static BankHolidayDto MapToDto(
        BankHoliday holiday)
    {
        return new BankHolidayDto
        {
            Id = holiday.Id,
            HolidayDate = holiday.HolidayDate,
            HolidayName = holiday.HolidayName,
            Year = holiday.Year
        };
    }
}
