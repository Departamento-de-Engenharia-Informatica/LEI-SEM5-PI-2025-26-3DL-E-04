// En la carpeta /Controllers/StaffMembersController.cs
using Microsoft.AspNetCore.Mvc;
using PortManagement.Models;
using PortManagement.Services;
using System;
using System.Threading.Tasks;

namespace PortManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffMembersController : ControllerBase
    {
        private readonly StaffMemberService _service;

        public StaffMembersController(StaffMemberService service)
        {
            _service = service;
        }

        // POST: api/staffmembers
        [HttpPost]
        public async Task<ActionResult<StaffMemberDto>> CreateStaffMember(CreateStaffMemberDto dto)
        {
            try
            {
                var staffMemberDto = await _service.CreateStaffMemberAsync(dto);
                // Devuelve un código 201 Created con la ubicación del nuevo recurso y el recurso mismo.
                return CreatedAtAction(nameof(GetStaffMemberById), new { id = staffMemberDto.Id }, staffMemberDto);
            }
            catch (Exception ex)
            {
                // Si algo va mal (ej. ID de cualificación inválido), devuelve un 400 Bad Request.
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/staffmembers/{id}/deactivate
        [HttpPut("{id}/deactivate")]
        public async Task<IActionResult> DeactivateStaffMember(Guid id)
        {
            var staffMemberDto = await _service.DeactivateStaffMemberAsync(id);

            if (staffMemberDto == null)
            {
                return NotFound(); // Si no se encuentra el ID, devuelve 404 Not Found.
            }

            return Ok(staffMemberDto); // Devuelve 200 OK con el miembro actualizado.
        }
        
        // GET: api/staffmembers/{id} - Endpoint de ejemplo para el CreatedAtAction
        [HttpGet("{id}")]
        public async Task<ActionResult<StaffMemberDto>> GetStaffMemberById(Guid id)
        {
            // Aquí iría la lógica para buscar y devolver un miembro por su ID.
            // Por ahora, es solo para que CreatedAtAction funcione.
            return Ok(); // Placeholder
        }
    }
}