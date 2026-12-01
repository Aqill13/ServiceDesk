using Application.Features.Departments.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Queries.GetAll
{
    public sealed record GetAllQuery() : IRequest<List<DepartmentResponse>>
    {
    }
}
