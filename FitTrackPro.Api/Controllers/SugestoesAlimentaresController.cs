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
    public class SugestoesAlimentaresController : ControllerBase
    {
        private readonly ISugestaoAlimentarService _sugestaoService;

        public SugestoesAlimentaresController(ISugestaoAlimentarService? sugestaoService)
        {
            _sugestaoService = sugestaoService!;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<ActionResult<IEnumerable<SugestaoAlimentarResponseDTO>>> GetSugestoesAlimentares()
        {
            var sugestoes = await _sugestaoService.GetAllAsync();
            return Ok(sugestoes);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<SugestaoAlimentarResponseDTO>> GetSugestaoAlimentar(int id)
        {
            var sugestao = await _sugestaoService.GetByIdAsync(id);
            if (sugestao == null) return NotFound(new { mensagem = "Sugestão alimentar não encontrada." });

            return Ok(sugestao);
        }

        [HttpPost]
        [Authorize(Roles = "Personal,Administrador")]
        public async Task<ActionResult<SugestaoAlimentarResponseDTO>> PostSugestaoAlimentar(SugestaoAlimentarRequestDTO request)
        {
            var novaSugestao = await _sugestaoService.CreateAsync(request);
            return CreatedAtAction(nameof(GetSugestaoAlimentar), new { id = novaSugestao.Id }, novaSugestao);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Personal,Administrador")]
        public async Task<IActionResult> PutSugestaoAlimentar(int id, SugestaoAlimentarRequestDTO request)
        {
            var sucesso = await _sugestaoService.UpdateAsync(id, request);
            if (!sucesso) return NotFound(new { mensagem = "Sugestão alimentar não encontrada para atualização." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<IActionResult> DeleteSugestaoAlimentar(int id)
        {
            var sucesso = await _sugestaoService.DeleteAsync(id);
            if (!sucesso) return NotFound(new { mensagem = "Sugestão alimentar não encontrada para exclusão." });

            return NoContent();
        }
    }
}