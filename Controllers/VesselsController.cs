using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PortManagement.Domain.Vessels;

namespace PortManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VesselsController : ControllerBase
    {
        private readonly VesselService _service;

        public VesselsController(VesselService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<VesselDto>>> GetAll()
        {
            try
            {
                var vessels = await _service.GetAllAsync();
                return Ok(vessels);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VesselDto>> GetById(Guid id)
        {
            try
            {
                var vessel = await _service.GetByIdAsync(id);
                if (vessel == null)
                    return NotFound();
                
                return Ok(vessel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("search/imo/{imo}")]
        public async Task<ActionResult<VesselDto>> GetByIMO(string imo)
        {
            try
            {
                var vessel = await _service.GetByIMOAsync(imo);
                if (vessel == null)
                    return NotFound();
                
                return Ok(vessel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<VesselDto>> Create([FromBody] CreateVesselDto dto)
        {
            try
            {
                var vessel = await _service.AddAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = vessel.Id }, vessel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<VesselDto>> Update(Guid id, [FromBody] UpdateVesselDto dto)
        {
            try
            {
                var vessel = await _service.UpdateAsync(id, dto);
                if (vessel == null)
                    return NotFound();

                return Ok(vessel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<VesselDto>> Delete(Guid id)
        {
            try
            {
                var vessel = await _service.DeleteAsync(id);
                if (vessel == null)
                    return NotFound();
                
                return Ok(vessel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}