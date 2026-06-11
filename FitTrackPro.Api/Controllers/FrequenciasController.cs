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
    public class FrequenciasController : ControllerBase
    {
        private readonly IFrequenciaService _frequenciaService;

        public FrequenciasController(IFrequenciaService frequenciaService)
        {
            _frequenciaService = frequenciaService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<ActionResult<IEnumerable<FrequenciaResponseDTO>>> GetFrequencias()
        {
            var frequencias = await _frequenciaService.GetAllAsync();
            return Ok(frequencias);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<FrequenciaResponseDTO>> GetFrequencia(int id)
        {
            var frequencia = await _frequenciaService.GetByIdAsync(id);
            if (frequencia == null) return NotFound(new { mensagem = "Registro de frequência não encontrado." });

            return Ok(frequencia);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Aluno")]
        public async Task<ActionResult<FrequenciaResponseDTO>> PostFrequencia(FrequenciaRequestDTO request)
        {
            var novaFrequencia = await _frequenciaService.CreateAsync(request);
            return CreatedAtAction(nameof(GetFrequencia), new { id = novaFrequencia.Id }, novaFrequencia);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutFrequencia(int id, FrequenciaRequestDTO request)
        {
            var sucesso = await _frequenciaService.UpdateAsync(id, request);
            if (!sucesso) return NotFound(new { mensagem = "Registro de frequência não encontrado para atualização." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteFrequencia(int id)
        {
            var sucesso = await _frequenciaService.DeleteAsync(id);
            if (!sucesso) return NotFound(new { mensagem = "Registro de frequência não encontrado para exclusão." });

            return NoContent();
        }
    }
}