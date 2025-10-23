using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DDDSample1.Domain.ShippingAgents;
using DDDSample1.Infrastructure.Shared;
using Microsoft.EntityFrameworkCore;

namespace DDDSample1.Infrastructure.ShippingAgents
{
    public class ShippingAgentORepository : IShippingAgentORepository
    {
        private readonly DDDSample1DbContext _context;
        private readonly DbSet<ShippingAgentOrganization> _objs;

        public ShippingAgentORepository(DDDSample1DbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _objs = context.ShippingAgentOrganizations ?? throw new ArgumentNullException(nameof(context.ShippingAgentOrganizations));
        }

        public async Task<List<ShippingAgentOrganization>> GetAllAsync()
        {
            return await _objs
                .Include(o => o.Representatives)
                .ToListAsync();
        }

        public async Task<ShippingAgentOrganization> GetByIdAsync(ShippingAgentOrganizationId id)
        {
            return await _objs
                .Include(o => o.Representatives)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<ShippingAgentOrganization>> GetByIdsAsync(List<ShippingAgentOrganizationId> ids)
        {
            return await _objs
                .Include(o => o.Representatives)
                .Where(o => ids.Contains(o.Id))
                .ToListAsync();
        }

        public async Task<ShippingAgentOrganization> AddAsync(ShippingAgentOrganization obj)
        {
            var entry = await _objs.AddAsync(obj);
            return entry.Entity;
        }

        public void Remove(ShippingAgentOrganization obj)
        {
            _objs.Remove(obj);
        }

        public async Task<ShippingAgentOrganization> FindByIdAsync(ShippingAgentOrganizationId id)
        {
            return await _objs
                .Include(o => o.Representatives)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        Task IShippingAgentORepository.AddAsync(ShippingAgentOrganization organization)
        {
            return AddAsync(organization);
        }
    }
}