using APBD_task7.DTOs;
using APBD_task7.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_task7.Controllers
{
    [ApiController]
    [Route("api/pcs")]
    public class PcController : ControllerBase
    {
        private readonly IPcService _pcService;
        public PcController(IPcService pcService)
        {
            _pcService = pcService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pcs = await _pcService.GetAll();

            return Ok(pcs);
        }

        [HttpGet("{id:int}/components")]
        public async Task<IActionResult> GetAllComponentsByPcId(int id)
        {
            var components = await _pcService.GetAllComponentsByPcId(id);

            if (components == null)
            {
                return NotFound($"PC with id {id} does not exist");
            }

            return Ok(components);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RequestPcDto request)
        {
            var pc = await _pcService.Create(request);

            return CreatedAtAction(nameof(GetAll), new { id = pc.Id }, pc);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, RequestPcDto request)
        {
            var pc = await _pcService.Update(id, request);

            if (pc == null)
            {
                return NotFound($"PC with id {id} does not exist. Cannot update");
            }

            return Ok(pc);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _pcService.Delete(id);

            if (!isDeleted)
            {
                return NotFound($"PC with id {id} does not exist. Cannot delete");
            }

            return NoContent();
        }
    }
}
