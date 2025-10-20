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

        // --- ENDPOINT EXISTENTE DE US 2.2.9 ---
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
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // --- ENDPOINTS NUEVOS AÑADIDOS PARA US 2.2.7 ---

        // PUT: api/vesselvisitnotifications/{id}/approve
        [HttpPut("{id}/approve")]
        public async Task<ActionResult<VesselVisitNotificationDto>> ApproveNotification(Guid id, ApproveNotificationDto dto)
        {
            try
            {
                // NOTA: En un proyecto real, el ID del oficial vendría del
                // token de autenticación (ej. HttpContext.User).
                var officerId = Guid.NewGuid(); // <-- ESTO ES UN PLACEHOLDER

                var notificationId = new VesselVisitNotificationId(id);
                var notificationDto = await _service.ApproveAsync(notificationId, dto, officerId);

                return Ok(notificationDto);
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex) // Ej. Dock ID inválido
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex) // Ej. "Solo se puede aprobar si está 'Submitted'"
            {
                return Conflict(new { message = ex.Message }); // 409 Conflict
            }
        }

        // PUT: api/vesselvisitnotifications/{id}/reject
        [HttpPut("{id}/reject")]
        public async Task<ActionResult<VesselVisitNotificationDto>> RejectNotification(Guid id, RejectNotificationDto dto)
        {
            try
            {
                var officerId = Guid.NewGuid(); // <-- PLACEHOLDER

                var notificationId = new VesselVisitNotificationId(id);
                var notificationDto = await _service.RejectAsync(notificationId, dto, officerId);

                return Ok(notificationDto);
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex) // Ej. Razón vacía
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex) // Ej. "Solo se puede rechazar si está 'Submitted'"
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}

// THE CODE ABOVE MUST GO IN THE SAME FILE AS 2.2.9 AND MAYBE ANOTHER MORE