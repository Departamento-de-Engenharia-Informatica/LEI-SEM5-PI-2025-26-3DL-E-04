using System.Threading.Tasks;
using DDDSample1.Domain.ShippingAgents;
using DDDSample1.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace DDDSample1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingAgentsController : ControllerBase
    {
        private readonly ShippingAgentOService _service;

        public ShippingAgentsController(ShippingAgentOService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "PortAuthorityOfficer")]
        [SwaggerOperation(Summary = "Register a new shipping agent organization")]
        [SwaggerResponse(201, "Organization created", typeof(ShippingAgentOrganizationDto))]
        [SwaggerResponse(400, "Invalid input")]
        public async Task<ActionResult<ShippingAgentOrganizationDto>> Register([FromBody] CreatingShippingAgentOrganizationDto dto)
        {
            try
            {
                var organization = await _service.RegisterOrganizationAsync(dto);
                return CreatedAtAction(nameof(Register), new { id = organization.Id }, organization);
            }
            catch (BusinessRuleValidationException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}