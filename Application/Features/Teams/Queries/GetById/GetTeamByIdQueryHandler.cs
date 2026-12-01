using Application.Common.Exceptions;
using Application.Features.Teams.DTOs;
using Application.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.Queries.GetById
{
    public class GetTeamByIdQueryHandler : IRequestHandler<GetTeamByIdQuery, TeamResponse>
    {
        private readonly ITeamRepository _teamRepository;
        public GetTeamByIdQueryHandler(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }
        public async Task<TeamResponse> Handle(GetTeamByIdQuery request, CancellationToken cancellationToken)
        {
            var team = await _teamRepository.GetByIdAsync(request.Id);
            if (team == null)
                throw new NotFoundException($"Team with ID {request.Id} not found.");
            return new TeamResponse(
                team.Id,
                team.Name,
                team.Description,
                team.IsActive);
        }
    }
}
