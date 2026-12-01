using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Commands.Update
{
    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateDepartmentCommandHandler(IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork)
        {
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(request.Id, cancellationToken);
            if (department is null)
                throw new NotFoundException($"Department with ID {request.Id} not found.");
            if (!department.IsActive)
                throw new ConflictException($"Department with ID {request.Id} is deactivated.");

            string name = request.Name.Trim();
            if (await _departmentRepository.ExistsByNameAsync(name, request.Id, cancellationToken))
                throw new ConflictException($"Department with name '{name}' already exists.");
            department.Update(name, request.Description?.Trim());
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
