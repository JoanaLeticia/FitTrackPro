using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;
using FitTrackPro.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace FitTrackPro.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PersonaisController : ControllerBase
    {
        private readonly IPersonalService _personalService;

        public PersonaisController(IPersonalService personalService)
        {
            _personalService = personalService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<IEnumerable<PersonalResponseDTO>>> GetPersonais()
        {
            var personais = await _personalService.GetAllAsync();
            return Ok(personais);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<PersonalResponseDTO>> GetPersonal(int id)
        {
            var personal = await _personalService.GetByIdAsync(id);
            if (personal == null) return NotFound(new { mensagem = "Personal não encontrado." });

            return Ok(personal);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<PersonalResponseDTO>> PostPersonal(PersonalRequestDTO request)
        {
            var novoPersonal = await _personalService.CreateAsync(request);
            return CreatedAtAction(nameof(GetPersonal), new { id = novoPersonal.Id }, novoPersonal);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<IActionResult> PutPersonal(int id, PersonalRequestDTO request)
        {
            var sucesso = await _personalService.UpdateAsync(id, request);
            if (!sucesso) return NotFound(new { mensagem = "Personal não encontrado para atualização." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeletePersonal(int id)
        {
            var sucesso = await _personalService.DeleteAsync(id);
            if (!sucesso) return NotFound(new { mensagem = "Personal não encontrado para exclusão." });

            return NoContent();
        }
    }
}