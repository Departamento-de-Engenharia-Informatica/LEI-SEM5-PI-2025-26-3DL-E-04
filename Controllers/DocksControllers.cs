using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using PortManagement.Models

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

        // GET: api/Docks (all)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DockDto>>> GetAll()
        {
            return await _service.GetAllAsync();
        }

        // GET: api/Docks/5 (specific id)
        [HttpGet("{id}")]
        public async Task<ActionResult<DockDto>> GetGetById(Guid id)
        {
            var dock = await _service.GetByIdAsync(new DockID(id)); //DOK

            if (dock == null)
            {
                return NotFound();
            }

            return dock;
        }

        // POST: api/Docks
        [HttpPost]
        public async Task<ActionResult<DockDto>> Create(CreatingCategoryDto dto) (???)
        {
            var dock = await _service.AddAsync(dto);

            return CreatedAtAction(nameof(GetGetById), new { id = dock.Id }, dock);
        }

        
        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public async Task<ActionResult<DockDto>> Update(Guid id, CategoryDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            try
            {
                var dock = await _service.UpdateAsync(dto);
                
                if (dock == null)
                {
                    return NotFound();
                }
                return Ok(dock);
            }
            catch(BusinessRuleValidationException ex) // (SPRAWDZIC CO TO ROBI)
            {
                return BadRequest(new {Message = ex.Message});
            }
        }

        // Inactivate: api/Docks/5  (DO WE NEED THAT???)
        [HttpDelete("{id}")]
        public async Task<ActionResult<DockDto>> SoftDelete(Guid id)
        {
            var dock = await _service.InactivateAsync(new DockId(id));

            if (dock == null)
            {
                return NotFound();
            }

            return Ok(dock);
        }
        
        // DELETE: api/dockegories/5
        [HttpDelete("{id}/hard")]
        public async Task<ActionResult<DockDto>> HardDelete(Guid id)
        {
            try
            {
                var dock = await _service.DeleteAsync(new dockegoryId(id));

                if (dock == null)
                {
                    return NotFound();
                }

                return Ok(dock);
            }
            catch(BusinessRuleValidationException ex)
            {
               return BadRequest(new {Message = ex.Message});
            }
        }
    }
}