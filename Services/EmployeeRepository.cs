using EmployeeDirectoryAPI.Models;

namespace EmployeeDirectoryAPI.Services;

public class EmployeeRepository
{
    private readonly List<Employee> _employees =
    [
        new(1, "Tanaka Yuki", "yuki.tanaka@example.co.jp", "HR", "HR Manager", new DateOnly(2019, 4, 1), true),
        new(2, "Suzuki Ken", "ken.suzuki@example.co.jp", "Finance", "Accountant", new DateOnly(2020, 10, 1), true),
        new(3, "Yamada Aoi", "aoi.yamada@example.co.jp", "General Affairs", "Admin Coordinator", new DateOnly(2022, 1, 15), true)
    ];

    private int _nextId = 4;

    public IReadOnlyList<Employee> GetAll(string? department = null, bool? activeOnly = true)
    {
        var query = _employees.AsEnumerable();

        if (activeOnly == true)
            query = query.Where(e => e.IsActive);

        if (!string.IsNullOrWhiteSpace(department))
            query = query.Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase));

        return query.OrderBy(e => e.FullName).ToList();
    }

    public Employee? GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

    public Employee Create(CreateEmployeeRequest request)
    {
        if (_employees.Any(e => e.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Email already exists.");

        var employee = new Employee(
            _nextId++,
            request.FullName,
            request.Email,
            request.Department,
            request.JobTitle,
            request.HireDate,
            true);

        _employees.Add(employee);
        return employee;
    }

    public Employee Update(int id, UpdateEmployeeRequest request)
    {
        var existing = GetById(id) ?? throw new KeyNotFoundException("Employee not found.");

        if (_employees.Any(e => e.Id != id && e.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Email already exists.");

        var updated = existing with
        {
            FullName = request.FullName,
            Email = request.Email,
            Department = request.Department,
            JobTitle = request.JobTitle,
            IsActive = request.IsActive
        };

        var index = _employees.FindIndex(e => e.Id == id);
        _employees[index] = updated;
        return updated;
    }

    public void Deactivate(int id)
    {
        var existing = GetById(id) ?? throw new KeyNotFoundException("Employee not found.");
        var index = _employees.FindIndex(e => e.Id == id);
        _employees[index] = existing with { IsActive = false };
    }
}
