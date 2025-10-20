using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using DDDSample.Domain.VesselVisitNotifications;
using DDDSample.Domain.Shared; // Para EntityNotFoundException

namespace DDDSample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VesselVisitNotificationsController : ControllerBase
    {
        private readonly VesselVisitNotificationService _service;

        public VesselVisitNotificationsController(VesselVisitNotificationService service)
        {
            _service = service;
        }

        // PUT: api/vesselvisitnotifications/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<VesselVisitNotificationDto>> UpdateNotification(Guid id, UpdateVesselVisitNotificationDto dto)
        {
            try
            {
                var notificationId = new VesselVisitNotificationId(id);
                var notificationDto = await _service.UpdateAsync(notificationId, dto);
                
                return Ok(notificationDto);
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex) // Ej. "Solo se puede modificar en InProgress"
            {
                return Conflict(new { message = ex.Message }); // 409 Conflict
            }
            catch (ArgumentException ex) // Ej. ID inválido
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}