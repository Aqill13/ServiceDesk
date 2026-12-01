using Application.Repositories;
using Domain.Features.Organization.Entities;
using ServiceDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class TeamRepository : EfRepositoryBase<Team>, ITeamRepository
    {
        public TeamRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public Task<bool> ExistsByNameAsync(string name, Guid? excludeId, CancellationToken cancellationToken)
        {
            return _dbContext.Set<Team>()
                .AnyAsync(t => t.Name == name && (!excludeId.HasValue || t.Id != excludeId.Value), cancellationToken);
        }
    }
}
