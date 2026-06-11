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
    public class MatriculaService : IMatriculaService
    {
        private readonly FitTrackDbContext _context;

        public MatriculaService(FitTrackDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MatriculaResponseDTO>> GetAllAsync()
        {
            var matriculas = await _context.Matriculas
                .Include(m => m.Aluno).ThenInclude(a => a.Usuario)
                .Include(m => m.Plano)
                .Include(m => m.Unidade)
                .ToListAsync();

            // Mapeia a lista de Models para uma lista de DTOs limpos
            return matriculas.Select(m => MapToResponseDTO(m));
        }

        public async Task<MatriculaResponseDTO?> GetByIdAsync(int id)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Aluno).ThenInclude(a => a.Usuario)
                .Include(m => m.Plano)
                .Include(m => m.Unidade)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (matricula == null) return null;

            return MapToResponseDTO(matricula);
        }

        public async Task<MatriculaResponseDTO> CreateAsync(MatriculaRequestDTO request)
        {
            var matricula = new Matricula
            {
                AlunoId = request.AlunoId,
                PlanoId = request.PlanoId,
                UnidadeId = request.UnidadeId,
                DataInicio = System.DateTime.Now,
                Status = "Ativa"
            };

            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();

            // Busca os dados complementares para preencher o ResponseDTO completo
            return await GetByIdAsync(matricula.Id) ?? MapToResponseDTO(matricula);
        }

        public async Task<bool> UpdateAsync(int id, MatriculaRequestDTO request)
        {
            var matricula = await _context.Matriculas.FindAsync(id);
            if (matricula == null) return false;

            matricula.AlunoId = request.AlunoId;
            matricula.PlanoId = request.PlanoId;
            matricula.UnidadeId = request.UnidadeId;

            _context.Entry(matricula).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var matricula = await _context.Matriculas.FindAsync(id);
            if (matricula == null) return false;

            _context.Matriculas.Remove(matricula);
            await _context.SaveChangesAsync();
            return true;
        }

        // Método auxiliar para transformar Model em DTO de forma limpa
        private static MatriculaResponseDTO MapToResponseDTO(Matricula m)
        {
            return new MatriculaResponseDTO
            {
                Id = m.Id,
                AlunoId = m.AlunoId,
                NomeAluno = m.Aluno?.Usuario?.Nome ?? "Aluno não mapeado",
                PlanoId = m.PlanoId,
                NomePlano = m.Plano?.Nome ?? "Plano não mapeado",
                ValorPlano = m.Plano?.Valor ?? 0,
                UnidadeId = m.UnidadeId,
                NomeUnidade = m.Unidade?.Nome ?? "Unidade não mapeada",
                DataInicio = m.DataInicio,
                Status = m.Status
            };
        }
    }
}