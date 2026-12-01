using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Commands.Deactivate
{
    public sealed record DeactivateDepartmentCommand(Guid Id) : IRequest;
}
