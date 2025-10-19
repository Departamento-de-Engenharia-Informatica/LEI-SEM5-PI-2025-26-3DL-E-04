using System.Threading.Tasks;
using DDDSample1.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DDDSample1.Infrastructure.ShippingAgents
{
    public class ShippingAgentORepository : BaseRepository<ShippingAgentOrganization, ShippingAgentOrganizationId, DDDSample1DbContext>, IShippingAgentORepository
    {
        public ShippingAgentORepository(DDDSample1DbContext context) : base(context.ShippingAgentOrganizations)
        {
        }

        public async Task<ShippingAgentOrganization> FindByIdAsync(ShippingAgentOrganizationId id)
        {
            return await DbSet
                .Include(o => o.Representatives)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task AddAsync(ShippingAgentOrganization organization)
        {
            await DbSet.AddAsync(organization);
        }
    }
}