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
    public class AlunosController : ControllerBase
    {
        private readonly IAlunoService _alunoService;

        public AlunosController(IAlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<ActionResult<IEnumerable<AlunoResponseDTO>>> GetAlunos()
        {
            var alunos = await _alunoService.GetAllAsync();
            return Ok(alunos);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<AlunoResponseDTO>> GetAluno(int id)
        {
            var aluno = await _alunoService.GetByIdAsync(id);
            if (aluno == null) return NotFound(new { mensagem = "Aluno não encontrado." });

            return Ok(aluno);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<AlunoResponseDTO>> PostAluno(AlunoRequestDTO request)
        {
            var novoAluno = await _alunoService.CreateAsync(request);
            return CreatedAtAction(nameof(GetAluno), new { id = novoAluno.Id }, novoAluno);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Aluno")]
        public async Task<IActionResult> PutAluno(int id, AlunoRequestDTO request)
        {
            var sucesso = await _alunoService.UpdateAsync(id, request);
            if (!sucesso) return NotFound(new { mensagem = "Aluno não encontrado para atualização." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteAluno(int id)
        {
            var sucesso = await _alunoService.DeleteAsync(id);
            if (!sucesso) return NotFound(new { mensagem = "Aluno não encontrado para exclusão." });

            return NoContent();
        }
    }
}