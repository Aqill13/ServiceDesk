using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Departments.Commands.Deactivate
{
    public class DeactivateDepartmentCommandHandler : IRequestHandler<DeactivateDepartmentCommand>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DeactivateDepartmentCommandHandler(IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork)
        {
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(DeactivateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(request.Id, cancellationToken);
            if (department is null)
                throw new NotFoundException($"Department with ID {request.Id} not found.");
            if (!department.IsActive)
                throw new ConflictException($"Department with ID {request.Id} is already deactivated.");
            department.Deactivate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
