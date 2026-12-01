using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.DTOs
{
    public sealed record DepartmentResponse(
        Guid Id,
        string Name,
        string? Description,
        bool IsActive);
}
