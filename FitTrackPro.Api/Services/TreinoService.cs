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
    public class TreinoService : ITreinoService
    {
        private readonly FitTrackDbContext _context;

        public TreinoService(FitTrackDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TreinoResponseDTO>> GetAllAsync()
        {
            var treinos = await _context.Treinos
                .Include(t => t.Aluno).ThenInclude(a => a.Usuario)
                .Include(t => t.Personal).ThenInclude(p => p.Usuario)
                .ToListAsync();

            return treinos.Select(MapToResponseDTO);
        }

        public async Task<TreinoResponseDTO?> GetByIdAsync(int id)
        {
            var treino = await _context.Treinos
                .Include(t => t.Aluno).ThenInclude(a => a.Usuario)
                .Include(t => t.Personal).ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (treino == null) return null;

            return MapToResponseDTO(treino);
        }

        public async Task<TreinoResponseDTO> CreateAsync(TreinoRequestDTO request)
        {
            var treino = new Treino
            {
                AlunoId = request.AlunoId,
                PersonalId = request.PersonalId,
                Nome = request.Nome,
                DataValidade = request.DataValidade
            };

            _context.Treinos.Add(treino);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(treino.Id) ?? MapToResponseDTO(treino);
        }

        public async Task<bool> UpdateAsync(int id, TreinoRequestDTO request)
        {
            var treino = await _context.Treinos.FindAsync(id);
            if (treino == null) return false;

            treino.AlunoId = request.AlunoId;
            treino.PersonalId = request.PersonalId;
            treino.Nome = request.Nome;
            treino.DataValidade = request.DataValidade;

            _context.Entry(treino).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var treino = await _context.Treinos.FindAsync(id);
            if (treino == null) return false;

            _context.Treinos.Remove(treino);
            await _context.SaveChangesAsync();
            return true;
        }

        // Método auxiliar para transformar o Model no DTO "achatado"
        private static TreinoResponseDTO MapToResponseDTO(Treino t)
        {
            return new TreinoResponseDTO
            {
                Id = t.Id,
                AlunoId = t.AlunoId,
                NomeAluno = t.Aluno?.Usuario?.Nome ?? "Aluno não mapeado",
                PersonalId = t.PersonalId,
                NomePersonal = t.Personal?.Usuario?.Nome ?? "Personal não mapeado",
                NomeTreino = t.Nome,
                DataValidade = t.DataValidade
            };
        }
    }
}