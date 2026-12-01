using Application.Features.Teams.DTOs;
using Application.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.Queries.GetAll
{
    public class GetAllTeamsQueryHandler : IRequestHandler<GetAllTeamsQuery, List<TeamResponse>>
    {
        private readonly ITeamRepository _teamRepository;
        public GetAllTeamsQueryHandler(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }
        public async Task<List<TeamResponse>> Handle(GetAllTeamsQuery request, CancellationToken cancellationToken)
        {
            var teams = await _teamRepository.GetAllAsync();
            return teams.Select(t => new TeamResponse(
                t.Id,
                t.Name,
                t.Description,
                t.IsActive)).ToList();
        }
    }
}
