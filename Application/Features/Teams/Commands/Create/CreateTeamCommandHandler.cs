using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Repositories;
using Domain.Features.Organization.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.Commands.Create
{
    public class CreateTeamCommandHandler : IRequestHandler<CreateTeamCommand, Guid>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CreateTeamCommandHandler(ITeamRepository teamRepository, IUnitOfWork unitOfWork)
        {
            _teamRepository = teamRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
        {
            string name = request.Name.Trim();
            if (await _teamRepository.ExistsByNameAsync(name, null, cancellationToken))
                throw new ConflictException("Team with this name already exists.");
            string? description = request.Description?.Trim();
            var team = new Team(name, description);
            await _teamRepository.AddAsync(team, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return team.Id;
        }
    }
}
