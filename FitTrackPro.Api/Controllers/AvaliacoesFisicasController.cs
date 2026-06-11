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
    public class AvaliacoesFisicasController : ControllerBase
    {
        private readonly IAvaliacaoFisicaService _avaliacaoService;

        public AvaliacoesFisicasController(IAvaliacaoFisicaService avaliacaoService)
        {
            _avaliacaoService = avaliacaoService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<ActionResult<IEnumerable<AvaliacaoFisicaResponseDTO>>> GetAvaliacoesFisicas()
        {
            var avaliacoes = await _avaliacaoService.GetAllAsync();
            return Ok(avaliacoes);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<AvaliacaoFisicaResponseDTO>> GetAvaliacaoFisica(int id)
        {
            var avaliacao = await _avaliacaoService.GetByIdAsync(id);
            if (avaliacao == null) return NotFound(new { mensagem = "Avaliação Física não encontrada." });

            return Ok(avaliacao);
        }

        [HttpPost]
        [Authorize(Roles = "Personal,Administrador")]
        public async Task<ActionResult<AvaliacaoFisicaResponseDTO>> PostAvaliacaoFisica(AvaliacaoFisicaRequestDTO request)
        {
            var novaAvaliacao = await _avaliacaoService.CreateAsync(request);
            return CreatedAtAction(nameof(GetAvaliacaoFisica), new { id = novaAvaliacao.Id }, novaAvaliacao);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Personal,Administrador")]
        public async Task<IActionResult> PutAvaliacaoFisica(int id, AvaliacaoFisicaRequestDTO request)
        {
            var sucesso = await _avaliacaoService.UpdateAsync(id, request);
            if (!sucesso) return NotFound(new { mensagem = "Avaliação Física não encontrada para atualização." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteAvaliacaoFisica(int id)
        {
            var sucesso = await _avaliacaoService.DeleteAsync(id);
            if (!sucesso) return NotFound(new { mensagem = "Avaliação Física não encontrada para exclusão." });

            return NoContent();
        }
    }
}