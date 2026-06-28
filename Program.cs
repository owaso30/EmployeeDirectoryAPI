using EmployeeDirectoryAPI.Models;
using EmployeeDirectoryAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<EmployeeRepository>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    name = "Employee Directory API",
    version = "1.0.0",
    description = "REST API for internal employee directory management."
}));

app.MapGet("/api/employees", (EmployeeRepository repo, string? department, bool? activeOnly) =>
    Results.Ok(repo.GetAll(department, activeOnly)));

app.MapGet("/api/employees/{id:int}", (int id, EmployeeRepository repo) =>
    repo.GetById(id) is { } employee ? Results.Ok(employee) : Results.NotFound());

app.MapPost("/api/employees", (CreateEmployeeRequest request, EmployeeRepository repo) =>
{
    try
    {
        var created = repo.Create(request);
        return Results.Created($"/api/employees/{created.Id}", created);
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
});

app.MapPut("/api/employees/{id:int}", (int id, UpdateEmployeeRequest request, EmployeeRepository repo) =>
{
    try
    {
        return Results.Ok(repo.Update(id, request));
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
});

app.MapDelete("/api/employees/{id:int}", (int id, EmployeeRepository repo) =>
{
    try
    {
        repo.Deactivate(id);
        return Results.NoContent();
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
});

app.Run();
