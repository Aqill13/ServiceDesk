using Application.Features.Teams.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.Queries.GetAll
{
    public sealed record GetAllTeamsQuery() : IRequest<List<TeamResponse>>;
}
