using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Commands.Update
{
    public sealed record UpdateDepartmentCommand(
        Guid Id,
        string Name,
        string? Description) : IRequest;
}
