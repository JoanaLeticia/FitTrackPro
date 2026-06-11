using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitTrackPro.Api.Data;
using FitTrackPro.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace FitTrackPro.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // A rota ficará: api/planos
    public class PlanosController : ControllerBase
    {
        private readonly FitTrackDbContext _context;

        // Injeção de Dependência: O ASP.NET entrega o contexto do banco pronto para usarmos
        public PlanosController(FitTrackDbContext context)
        {
            _context = context;
        }

        // GET: api/planos
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Plano>>> GetPlanos()
        {
            // Vai no banco e busca todos os planos de forma assíncrona
            return await _context.Planos.ToListAsync();
        }

        // GET: api/planos/1
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Plano>> GetPlano(int id)
        {
            var plano = await _context.Planos.FindAsync(id);

            if (plano == null)
            {
                return NotFound(new { mensagem = "Plano não encontrado." });
            }

            return plano;
        }

        // POST: api/planos
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<Plano>> PostPlano(Plano plano)
        {
            _context.Planos.Add(plano);
            await _context.SaveChangesAsync();

            // Retorna o status 201 (Created) e a URL para acessar o novo plano
            return CreatedAtAction(nameof(GetPlano), new { id = plano.Id }, plano);
        }

        // PUT: api/planos/1
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutPlano(int id, Plano plano)
        {
            if (id != plano.Id)
            {
                return BadRequest(new { mensagem = "O ID da URL não bate com o ID do corpo da requisição." });
            }

            _context.Entry(plano).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Planos.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent(); // Status 204: Sucesso, mas sem conteúdo para retornar
        }

        // DELETE: api/planos/1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeletePlano(int id)
        {
            var plano = await _context.Planos.FindAsync(id);
            if (plano == null)
            {
                return NotFound();
            }

            _context.Planos.Remove(plano);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}