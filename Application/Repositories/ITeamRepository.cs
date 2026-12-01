using Application.Common.Interfaces;
using Domain.Features.Organization.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories
{
    public interface ITeamRepository : IRepository<Team>
    {
        Task<bool> ExistsByNameAsync(string name, Guid? excludeId, CancellationToken cancellationToken);
    }
}
