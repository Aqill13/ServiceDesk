using Application.Features.Departments.DTOs;
using Application.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Queries.GetAll
{
    public class GetAllQueryHandler : IRequestHandler<GetAllQuery, List<DepartmentResponse>>
    {
        private readonly IDepartmentRepository _departmentRepository;
        public GetAllQueryHandler(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<List<DepartmentResponse>> Handle(GetAllQuery request, CancellationToken cancellationToken)
        {
            var departments = await _departmentRepository.GetAllAsync();
            return departments.Select(d => new DepartmentResponse(
                d.Id,
                d.Name,
                d.Description,
                d.IsActive)).ToList();
        }
    }
}
