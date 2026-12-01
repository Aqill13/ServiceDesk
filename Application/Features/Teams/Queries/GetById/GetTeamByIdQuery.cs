using Application.Features.Teams.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.Queries.GetById
{
    public sealed record GetTeamByIdQuery(Guid Id) : IRequest<TeamResponse>;
}
