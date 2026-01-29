using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using practicaSr.Dtos;
using practicaSr.Interfaz;
using practicaSr.Models;
using System.Net.NetworkInformation;

namespace practicaSr.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ParticipanteController : ControllerBase
    {
        private readonly IUParticipanteRepository _participanteRepository;
        private readonly IMapper _mapper;

        public ParticipanteController(IUParticipanteRepository participanteRepository, IMapper mapper)
        {
            _participanteRepository = participanteRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParticipanteDto>>> GetParticipantes()
        {
            var participantes = await _participanteRepository.GetAllAsync();

            var participantesDto = _mapper.Map<IEnumerable<ParticipanteDto>>(participantes);

            return Ok(participantesDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ParticipanteDto>> GetParticipante(int id)
        {
            var participante = await _participanteRepository.GetByIdAsync(id);

            if (participante == null)
            {
                return NotFound(new { estatus = false, message = $"No se encontró el participante con ID {id}" });
            }

            var participanteDto = _mapper.Map<ParticipanteDto>(participante);
            return Ok(participanteDto);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CrearParticipante(ParticipanteDto participanteDto)
        {
            var participante = _mapper.Map<Participante>(participanteDto);

            var success = await _participanteRepository.AddAsync(participante);

            if (!success) return BadRequest(new
            {
                estatus = false,
                mensaje = "No se pudo guardar el participante"
            });

            return Ok(new
            {
                estatus = true,
                message = "Guardado con éxito",
                data = participanteDto
            });
        }
    }
}
