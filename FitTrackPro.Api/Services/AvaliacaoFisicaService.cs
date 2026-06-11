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
    public class AvaliacaoFisicaService : IAvaliacaoFisicaService
    {
        private readonly FitTrackDbContext _context;

        public AvaliacaoFisicaService(FitTrackDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AvaliacaoFisicaResponseDTO>> GetAllAsync()
        {
            var avaliacoes = await _context.AvaliacoesFisicas
                .Include(a => a.Aluno).ThenInclude(al => al.Usuario)
                .Include(a => a.Personal).ThenInclude(p => p.Usuario)
                .ToListAsync();

            return avaliacoes.Select(MapToResponseDTO);
        }

        public async Task<AvaliacaoFisicaResponseDTO?> GetByIdAsync(int id)
        {
            var avaliacao = await _context.AvaliacoesFisicas
                .Include(a => a.Aluno).ThenInclude(al => al.Usuario)
                .Include(a => a.Personal).ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (avaliacao == null) return null;

            return MapToResponseDTO(avaliacao);
        }

        public async Task<AvaliacaoFisicaResponseDTO> CreateAsync(AvaliacaoFisicaRequestDTO request)
        {
            var avaliacao = new AvaliacaoFisica
            {
                AlunoId = request.AlunoId,
                PersonalId = request.PersonalId,
                Peso = request.Peso,
                PercentualGordura = request.PercentualGordura,
                DataAvaliacao = DateTime.Now // Gravamos a data exata do momento do registro
            };

            _context.AvaliacoesFisicas.Add(avaliacao);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(avaliacao.Id) ?? MapToResponseDTO(avaliacao);
        }

        public async Task<bool> UpdateAsync(int id, AvaliacaoFisicaRequestDTO request)
        {
            var avaliacao = await _context.AvaliacoesFisicas.FindAsync(id);
            if (avaliacao == null) return false;

            avaliacao.AlunoId = request.AlunoId;
            avaliacao.PersonalId = request.PersonalId;
            avaliacao.Peso = request.Peso;
            avaliacao.PercentualGordura = request.PercentualGordura;

            _context.Entry(avaliacao).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var avaliacao = await _context.AvaliacoesFisicas.FindAsync(id);
            if (avaliacao == null) return false;

            _context.AvaliacoesFisicas.Remove(avaliacao);
            await _context.SaveChangesAsync();
            return true;
        }

        private static AvaliacaoFisicaResponseDTO MapToResponseDTO(AvaliacaoFisica a)
        {
            return new AvaliacaoFisicaResponseDTO
            {
                Id = a.Id,
                AlunoId = a.AlunoId,
                NomeAluno = a.Aluno?.Usuario?.Nome ?? "Aluno não mapeado",
                PersonalId = a.PersonalId,
                NomePersonal = a.Personal?.Usuario?.Nome ?? "Personal não mapeado",
                DataAvaliacao = a.DataAvaliacao,
                Peso = a.Peso,
                PercentualGordura = a.PercentualGordura
            };
        }
    }
}