using System.Threading.Tasks;
using DDDSample1.Domain.Shared;

namespace DDDSample1.Domain.ShippingAgents
{
    public interface IShippingAgentORepository : IRepository<ShippingAgentOrganization, ShippingAgentOrganizationId>
    {
        Task<ShippingAgentOrganization> FindByIdAsync(ShippingAgentOrganizationId id);
        new Task AddAsync(ShippingAgentOrganization organization);
    }
}