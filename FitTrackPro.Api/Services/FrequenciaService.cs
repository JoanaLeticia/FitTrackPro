using Microsoft.EntityFrameworkCore;
using FitTrackPro.Api.Data;
using FitTrackPro.Api.DTOs;
using FitTrackPro.Api.Interfaces;
using FitTrackPro.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrackPro.Api.Services
{
    public class FrequenciaService : IFrequenciaService
    {
        private readonly FitTrackDbContext _context;

        public FrequenciaService(FitTrackDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FrequenciaResponseDTO>> GetAllAsync()
        {
            var frequencias = await _context.Frequencias
                .Include(f => f.Aluno).ThenInclude(a => a.Usuario)
                .Include(f => f.Unidade)
                .ToListAsync();

            return frequencias.Select(MapToResponseDTO);
        }

        public async Task<FrequenciaResponseDTO?> GetByIdAsync(int id)
        {
            var frequencia = await _context.Frequencias
                .Include(f => f.Aluno).ThenInclude(a => a.Usuario)
                .Include(f => f.Unidade)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (frequencia == null) return null;

            return MapToResponseDTO(frequencia);
        }

        public async Task<FrequenciaResponseDTO> CreateAsync(FrequenciaRequestDTO request)
        {
            var frequencia = new Frequencia
            {
                AlunoId = request.AlunoId,
                UnidadeId = request.UnidadeId,
                DataHoraEntrada = DateTime.Now // Pega a hora exata do servidor
            };

            _context.Frequencias.Add(frequencia);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(frequencia.Id) ?? MapToResponseDTO(frequencia);
        }

        public async Task<bool> UpdateAsync(int id, FrequenciaRequestDTO request)
        {
            var frequencia = await _context.Frequencias.FindAsync(id);
            if (frequencia == null) return false;

            frequencia.AlunoId = request.AlunoId;
            frequencia.UnidadeId = request.UnidadeId;
            // Repare que NÃO atualizamos a DataHoraEntrada para não fraudar o histórico

            _context.Entry(frequencia).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var frequencia = await _context.Frequencias.FindAsync(id);
            if (frequencia == null) return false;

            _context.Frequencias.Remove(frequencia);
            await _context.SaveChangesAsync();
            return true;
        }

        private static FrequenciaResponseDTO MapToResponseDTO(Frequencia f)
        {
            return new FrequenciaResponseDTO
            {
                Id = f.Id,
                AlunoId = f.AlunoId,
                NomeAluno = f.Aluno?.Usuario?.Nome ?? "Aluno não encontrado",
                UnidadeId = f.UnidadeId,
                NomeUnidade = f.Unidade?.Nome ?? "Unidade não encontrada",
                DataHoraEntrada = f.DataHoraEntrada
            };
        }
    }
}