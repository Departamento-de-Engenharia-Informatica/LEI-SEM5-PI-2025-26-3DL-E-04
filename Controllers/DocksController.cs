using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

using PortManagement.Domain.Shared;
using PortManagement.Domain.Docks

namespace PortManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocksController : ControllerBase
    {
        private readonly DockService _service;

        public DocksController(DockService service)
        {
            _service = service;
        }

        // GET: api/Docks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DockDto>>> GetAll()
        {
            return await _service.GetAllAsync();
        }

        // GET: api/Docks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DockDto>> GetGetById(Guid id)
        {
            var cat = await _service.GetByIdAsync(new DockId(id));

            if (cat == null)
            {
                return NotFound();
            }

            return cat;
        }

        // POST: api/Docks
        [HttpPost]
        public async Task<ActionResult<DockDto>> CreateDockAsync(CreateDockDto dto)
        {
            var dock = await _service.AddDockAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = dock.Id }, dock);
        }

        
        // PUT: api/Docks/5
        [HttpPut("{id}")]
        public async Task<ActionResult<DockDto>> UpdateDockAsync(Guid id, DockDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            try
            {
                var dock = await _service.UpdateDockAsync(id, dto);
                
                if (dock == null)
                {
                    return NotFound();
                }
                return Ok(dock);
            }
            catch (BusinessRuleValidationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}

        // // Inactivate: api/Docks/5  (DO WE NEED THAT???)
        // [HttpDelete("{id}")]
        // public async Task<ActionResult<DockDto>> SoftDelete(Guid id)
        // {
        //     var dock = await _service.InactivateAsync(id);

        //     if (dock == null)
        //     {
        //         return NotFound();
        //     }

        //     return Ok(dock);
        // }
        
        // // DELETE: api/Docks/5
        // [HttpDelete("{id}/hard")]
        // public async Task<ActionResult<DockDto>> HardDelete(Guid id)
        // {
        //     try
        //     {
        //         var dock = await _service.DeleteAsync(id);

        //         if (dock == null)
        //         {
        //             return NotFound();
        //         }

        //         return Ok(dock);
        //     }
        //     catch (BusinessRuleValidationException ex)
        //     {
        //         return BadRequest(new { Message = ex.Message });
        //     }
        // }
 // // GET: api/Docks (all)
        // [HttpGet]
        // public async Task<ActionResult<IEnumerable<DockDto>>> GetAll()
        // {
        //     return await _service.GetAllAsync();
        // }

        // // GET: api/Docks/5 (specific id)
        // [HttpGet("{id}")]
        // public async Task<ActionResult<DockDto>> GetById(Guid id)
        // {
        //     var dock = await _service.GetByIdAsync(id);

        //     if (dock == null)
        //     {
        //         return NotFound();
        //     }

        //     return dock;
        // }