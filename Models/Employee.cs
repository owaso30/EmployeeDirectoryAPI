namespace EmployeeDirectoryAPI.Models;

public record Employee(
    int Id,
    string FullName,
    string Email,
    string Department,
    string JobTitle,
    DateOnly HireDate,
    bool IsActive
);

public record CreateEmployeeRequest(
    string FullName,
    string Email,
    string Department,
    string JobTitle,
    DateOnly HireDate
);

public record UpdateEmployeeRequest(
    string FullName,
    string Email,
    string Department,
    string JobTitle,
    bool IsActive
);
