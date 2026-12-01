using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Repositories;
using Domain.Features.Organization.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Commands.Create
{
    public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Guid>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateDepartmentCommandHandler(IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork)
        {
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            string name = request.Name.Trim();
            if (await _departmentRepository.ExistsByNameAsync(name, null, cancellationToken))
                throw new ConflictException("Department with this name already exists.");

            string? description = request.Description?.Trim();
            var department = new Department(name, description);
            await _departmentRepository.AddAsync(department, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return department.Id;
        }
    }
}
