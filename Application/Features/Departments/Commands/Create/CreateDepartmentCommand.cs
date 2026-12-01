using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Commands.Create
{
    public sealed record CreateDepartmentCommand(
        string Name,
        string? Description) : IRequest<Guid>;
}
