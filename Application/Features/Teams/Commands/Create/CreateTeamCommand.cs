using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.Commands.Create
{
    public sealed record CreateTeamCommand(
        string Name,
        string? Description
    ) : IRequest<Guid>;
}
