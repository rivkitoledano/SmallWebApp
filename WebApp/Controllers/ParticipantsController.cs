using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs;
using WebApp.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantsController : ControllerBase
    {
        private readonly IParticipantsService _service;

        public ParticipantsController(IParticipantsService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ParticipantResponse>>> GetAll()
        {
            var participants = await _service.GetAllAsync();
            return Ok(participants);
        }

        [HttpPost]
        public async Task<ActionResult<ParticipantResponse>> Create(CreateParticipantRequest dto)
        {
            var p = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = p.Id }, p);
        }
    }
}
