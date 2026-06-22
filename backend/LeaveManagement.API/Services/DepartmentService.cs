using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IGenericRepository<Department> _repository;

    public DepartmentService(
        IGenericRepository<Department> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DepartmentDto>>
        GetAllAsync()
    {
        var departments =
            await _repository.GetAllAsync();

        return departments
            .OrderBy(x => x.Name)
            .Select(x => new DepartmentDto
            {
                Id = x.Id,
                Name = x.Name
            });
    }

    public async Task<DepartmentDto> CreateAsync(
        CreateDepartmentDto dto)
    {
        var name = dto.Name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new Exception(
                "Department name is required");

        var exists =
            await _repository.FindAsync(
                x => x.Name == name);

        if (exists != null)
            throw new Exception(
                "Department already exists");

        var department = new Department
        {
            Name = name
        };

        await _repository.AddAsync(department);
        await _repository.SaveAsync();

        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name
        };
    }
}
