using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.DTOs
{
    public sealed record TeamResponse(
        Guid Id,
        string Name,
        string? Description,
        bool IsActive
    );
}
