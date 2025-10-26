using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

using DDDSample1.Domain.Shared;
using DDDSample1.Domain.VesselVisitNotifications;

namespace DDDSample1.Controllers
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

        // GET: api/VesselVisitNotifications
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VesselVisitNotificationDto>>> GetAll()
        {
            return Ok(await _service.GetAllNotificationsAsync());
        }

        // GET: api/VesselVisitNotifications/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VesselVisitNotificationDto>> GetById(Guid id)
        {
            var VesselVisitNotification = await _service.GetNotificationByIdAsync(new VesselVisitNotificationId(id));

            if (VesselVisitNotification == null)
            {
                return NotFound();
            }

            return Ok(VesselVisitNotification);
        }
        
        // POST: api/VesselVisitNotifications
        [HttpPost]
        public async Task<ActionResult<VesselVisitNotificationDto>> CreateAsync(CreatingVesselVisitNotificationDto dto)
        {
            var VesselVisitNotification = await _service.AddVesselVisitNotificationAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = VesselVisitNotification.Id }, VesselVisitNotification);
        }


        // PUT: api/VesselVisitNotifications/5
        [HttpPut("{id}")]
        public async Task<ActionResult<VesselVisitNotificationDto>> UpdateAsync(UpdatingVesselVisitNotificationDto dto, Guid id)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            try
            {
                var vesselVisitNotification = await _service.UpdateVesselVisitNotificationAsync(dto, id);

                if (vesselVisitNotification == null)
                {
                    return NotFound();
                }
                return Ok(vesselVisitNotification);
            }
            catch (BusinessRuleValidationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        //POST api/VesselVisitNotification/{id}/submit
        [HttpPost("{id}/submit")]

        public async Task<ActionResult<VesselVisitNotificationDto>> SubmitAsync(Guid id)
        {
            try
            {
                var vesselVisitNotification = await _service.SubmitVesselVisitNotificationAsync(id);

                if (vesselVisitNotification == null)
                {
                    return NotFound(new { Message = "Vessel Visit Notification not found." });
                }

                return Ok(vesselVisitNotification);
            }
            catch (BusinessRuleValidationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        //POST api/VesselVisitNotifications/{id}/approve
        [HttpPost("{id}/approve")]
        public async Task<ActionResult<VesselVisitNotificationDto>> ApproveAsync(Guid id)
        {
            try
            {
                var vesselVisitNotification = await _service.ApproveVesselVisitNotificationAsync(id);

                if (vesselVisitNotification == null)
                {
                    return NotFound(new { Message = "Vessel Visit Notification not found." });
                }

                return Ok(vesselVisitNotification);
            }
            catch (BusinessRuleValidationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        //POST api/vesselvisits/{id}/reject
        [HttpPost("{id}/reject")]
        public async Task<ActionResult<VesselVisitNotificationDto>> RejectAsync(Guid id)
        {
            try
            {
                var vesselVisitNotification = await _service.RejectVesselVisitNotificationAsync(id);

                if (vesselVisitNotification == null)
                {
                    return NotFound(new { Message = "Vessel Visit Notification not found." });
                }

                return Ok(vesselVisitNotification);
            }
            catch (BusinessRuleValidationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}

        