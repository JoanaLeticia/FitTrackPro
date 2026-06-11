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
    public class MatriculasController : ControllerBase
    {
        private readonly IMatriculaService _matriculaService;

        public MatriculasController(IMatriculaService matriculaService)
        {
            _matriculaService = matriculaService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Personal")]
        public async Task<ActionResult<IEnumerable<MatriculaResponseDTO>>> GetMatriculas()
        {
            var matriculas = await _matriculaService.GetAllAsync();
            return Ok(matriculas);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Personal,Aluno")]
        public async Task<ActionResult<MatriculaResponseDTO>> GetMatricula(int id)
        {
            var matricula = await _matriculaService.GetByIdAsync(id);
            if (matricula == null) return NotFound(new { mensagem = "Matrícula não encontrada." });

            return Ok(matricula);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<MatriculaResponseDTO>> PostMatricula(MatriculaRequestDTO request)
        {
            var novaMatricula = await _matriculaService.CreateAsync(request);
            return CreatedAtAction(nameof(GetMatricula), new { id = novaMatricula.Id }, novaMatricula);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutMatricula(int id, MatriculaRequestDTO request)
        {
            var sucesso = await _matriculaService.UpdateAsync(id, request);
            if (!sucesso) return NotFound(new { mensagem = "Matrícula não encontrada para atualização." });

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteMatricula(int id)
        {
            var sucesso = await _matriculaService.DeleteAsync(id);
            if (!sucesso) return NotFound(new { mensagem = "Matrícula não encontrada para exclusão." });

            return NoContent();
        }
    }
}