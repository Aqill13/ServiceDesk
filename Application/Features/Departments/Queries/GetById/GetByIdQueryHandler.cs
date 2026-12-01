using Application.Common.Exceptions;
using Application.Features.Departments.DTOs;
using Application.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Queries.GetById
{
    public class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, DepartmentResponse>
    {
        private readonly IDepartmentRepository _departmentRepository;
        public GetByIdQueryHandler(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }
        public async Task<DepartmentResponse> Handle(GetByIdQuery request, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(request.Id);
            if (department is null)
                throw new NotFoundException($"Department with Id {request.Id} not found.");
            return new DepartmentResponse(
                department.Id, 
                department.Name, 
                department.Description, 
                department.IsActive);
        }
    }
}
