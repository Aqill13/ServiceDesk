using Application.Features.Departments.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Queries.GetById
{
    public sealed record GetByIdQuery(Guid Id) : IRequest<DepartmentResponse>
    {
    }
}
