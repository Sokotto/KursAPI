using KursAPI.Models;
using KursAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace KursAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]

    public class EditionsController : ControllerBase
    {
        private readonly EditionsService editionService;

        public EditionsController(EditionsService service)
        {
            this.editionService = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Editions>>> GetAllEditions()
        {
            return Ok(await editionService.GetAll());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Editions>> GetEditionById(int id)
        {
            var edition = await editionService.GetById(id);
            if (edition == null) return NotFound();
            return Ok(edition);
        }
        [HttpPost]
        public async Task<ActionResult<Editions>> CreateEdition([FromBody] Editions edition)
        {
            await editionService.Create(edition);
            return CreatedAtAction(nameof(GetEditionById), new { Id= edition.EditionId }, edition);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Editions>> UpdateEdition(int id,[FromBody] Editions edition)
        {
            if (edition.EditionId != id) return BadRequest();
            await editionService.Update(edition);
            return Ok(edition);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await editionService.Delete(id);
            return NoContent();
        }   
    }
}
