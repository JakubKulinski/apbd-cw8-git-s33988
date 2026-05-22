using apbd_cw8_git_s33988.DTOs;
using apbd_cw8_git_s33988.Services;
using apbd_cw8_git_s33988.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace apbd_cw8_git_s33988.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IDbService _dbService;
        
        public PatientsController(IDbService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients([FromQuery] string? search)
        {
            var result = await _dbService.GetPatientsAsync(search);
            return Ok(result);
        }

        [HttpPost("{pesel}/bedassignments")]

        public async Task<IActionResult> CreateBedAssignment(
            [FromRoute] string pesel,
            [FromBody] CreateBedAssignmentDto dto)
        {
            try
            {
                var created = await _dbService.CreateBedAssignmentAsync(dto, pesel);
                return CreatedAtAction(nameof(GetPatients), new { id = created.Id }, created);
            }
            catch (NotFoundException e)
            {
                return NotFound(e.Message);
            }
            catch (BadRequestException e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
