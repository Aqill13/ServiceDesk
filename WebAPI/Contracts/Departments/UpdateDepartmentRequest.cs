namespace WebAPI.Contracts.Departments
{
    public sealed record UpdateDepartmentRequest(
        string Name,
        string? Description
    );
}
