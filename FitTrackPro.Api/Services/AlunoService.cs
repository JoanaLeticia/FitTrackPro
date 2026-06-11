using Microsoft.EntityFrameworkCore;
using FitTrackPro.Api.Data;
using FitTrackPro.Api.DTOs;
using FitTrackPro.Api.Interfaces;
using FitTrackPro.Api.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrackPro.Api.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly FitTrackDbContext _context;

        public AlunoService(FitTrackDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AlunoResponseDTO>> GetAllAsync()
        {
            var alunos = await _context.Alunos
                .Include(a => a.Usuario)
                .ToListAsync();

            return alunos.Select(MapToResponseDTO);
        }

        public async Task<AlunoResponseDTO?> GetByIdAsync(int id)
        {
            var aluno = await _context.Alunos
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aluno == null) return null;

            return MapToResponseDTO(aluno);
        }

        public async Task<AlunoResponseDTO> CreateAsync(AlunoRequestDTO request)
        {
            var aluno = new Aluno
            {
                UsuarioId = request.UsuarioId,
                Telefone = request.Telefone,
                ContatoEmergencia = request.ContatoEmergencia,
                ObjetivoPrincipal = request.ObjetivoPrincipal
            };

            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(aluno.Id) ?? MapToResponseDTO(aluno);
        }

        public async Task<bool> UpdateAsync(int id, AlunoRequestDTO request)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null) return false;

            aluno.UsuarioId = request.UsuarioId;
            aluno.Telefone = request.Telefone;
            aluno.ContatoEmergencia = request.ContatoEmergencia;
            aluno.ObjetivoPrincipal = request.ObjetivoPrincipal;

            _context.Entry(aluno).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null) return false;

            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();
            return true;
        }

        private static AlunoResponseDTO MapToResponseDTO(Aluno a)
        {
            return new AlunoResponseDTO
            {
                Id = a.Id,
                UsuarioId = a.UsuarioId,
                Nome = a.Usuario?.Nome ?? "Usuário não encontrado",
                Email = a.Usuario?.Email ?? "Sem E-mail",
                Telefone = a.Telefone,
                ContatoEmergencia = a.ContatoEmergencia,
                ObjetivoPrincipal = a.ObjetivoPrincipal
            };
        }
    }
}