using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using DDDSample1.Domain.VesselTypes;

namespace DDDSample1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VesselTypesController : ControllerBase
    {
        private readonly VesselTypeService _service;

        public VesselTypesController(VesselTypeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<VesselTypeDto>>> GetAll()
        {
            try
            {
                var vesselTypes = await _service.GetAllAsync();
                return Ok(vesselTypes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VesselTypeDto>> GetById(Guid id)
        {
            try
            {
                var vesselType = await _service.GetByIdAsync(id);
                if (vesselType == null)
                    return NotFound();
                
                return Ok(vesselType);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<VesselTypeDto>> Create([FromBody] CreatingVesselTypeDto dto)
        {
            try
            {
                var vesselType = await _service.AddAsync(dto);

                return CreatedAtAction(nameof(GetById), new { id = vesselType.Id }, vesselType);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<VesselTypeDto>> Update(Guid id, [FromBody] UpdatingVesselTypeDto dto)
        {
            try
            {
                dto.Id = id;
                var vesselType = await _service.UpdateAsync(dto);
                if (vesselType == null)
                    return NotFound();
                
                return Ok(vesselType);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<VesselTypeDto>> Delete(Guid id)
        {
            try
            {
                var vesselType = await _service.DeleteAsync(id);
                if (vesselType == null)
                    return NotFound();
                
                return Ok(vesselType);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}