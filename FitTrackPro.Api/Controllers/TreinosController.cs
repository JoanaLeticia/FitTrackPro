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
    public class TreinosController : ControllerBase
    {
        private readonly ITreinoService _treinoService;

        public TreinosController(ITreinoService treinoService)
        {
            _treinoService = treinoService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<ActionResult<IEnumerable<TreinoResponseDTO>>> GetTreinos()
        {
            var treinos = await _treinoService.GetAllAsync();
            return Ok(treinos);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<TreinoResponseDTO>> GetTreino(int id)
        {
            var treino = await _treinoService.GetByIdAsync(id);
            if (treino == null) return NotFound(new { mensagem = "Treino não encontrado." });

            return Ok(treino);
        }

        [HttpPost]
        [Authorize(Roles = "Personal,Administrador")]
        public async Task<ActionResult<TreinoResponseDTO>> PostTreino(TreinoRequestDTO request)
        {
            var novoTreino = await _treinoService.CreateAsync(request);
            return CreatedAtAction(nameof(GetTreino), new { id = novoTreino.Id }, novoTreino);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Personal,Administrador")]
        public async Task<IActionResult> PutTreino(int id, TreinoRequestDTO request)
        {
            var sucesso = await _treinoService.UpdateAsync(id, request);
            if (!sucesso) return NotFound(new { mensagem = "Treino não encontrado para atualização." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<IActionResult> DeleteTreino(int id)
        {
            var sucesso = await _treinoService.DeleteAsync(id);
            if (!sucesso) return NotFound(new { mensagem = "Treino não encontrado para exclusão." });

            return NoContent();
        }
    }
}