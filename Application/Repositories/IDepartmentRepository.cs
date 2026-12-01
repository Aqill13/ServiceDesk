using Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories
{
    public interface IDepartmentRepository : IRepository<Domain.Features.Organization.Entities.Department>
    {
        Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    }
}
