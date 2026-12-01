using Domain.Features.Organization.Entities;
using ServiceDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Application.Repositories;

namespace Infrastructure.Persistence.Repositories
{
    public class DepartmentRepository : EfRepositoryBase<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            return _dbContext.Set<Department>()
                .AnyAsync(d => d.Name == name && (!excludeId.HasValue || d.Id != excludeId.Value), cancellationToken);
        }
    }
}
