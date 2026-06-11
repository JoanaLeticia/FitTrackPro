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
    public class SugestaoAlimentarService : ISugestaoAlimentarService
    {
        private readonly FitTrackDbContext _context;

        public SugestaoAlimentarService(FitTrackDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SugestaoAlimentarResponseDTO>> GetAllAsync()
        {
            var sugestoes = await _context.SugestoesAlimentares
                .Include(s => s.Aluno).ThenInclude(a => a.Usuario)
                .Include(s => s.Personal).ThenInclude(p => p.Usuario)
                .ToListAsync();

            return sugestoes.Select(MapToResponseDTO);
        }

        public async Task<SugestaoAlimentarResponseDTO?> GetByIdAsync(int id)
        {
            var sugestao = await _context.SugestoesAlimentares
                .Include(s => s.Aluno).ThenInclude(a => a.Usuario)
                .Include(s => s.Personal).ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sugestao == null) return null;

            return MapToResponseDTO(sugestao);
        }

        public async Task<SugestaoAlimentarResponseDTO> CreateAsync(SugestaoAlimentarRequestDTO request)
        {
            var sugestao = new SugestaoAlimentar
            {
                AlunoId = request.AlunoId,
                PersonalId = request.PersonalId,
                MetaId = request.MetaId,
                Descricao = request.Descricao,
                CaloriasAlvo = request.CaloriasAlvo,
                DataCriacao = DateTime.Now
            };

            _context.SugestoesAlimentares.Add(sugestao);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(sugestao.Id) ?? MapToResponseDTO(sugestao);
        }

        public async Task<bool> UpdateAsync(int id, SugestaoAlimentarRequestDTO request)
        {
            var sugestao = await _context.SugestoesAlimentares.FindAsync(id);
            if (sugestao == null) return false;

            sugestao.AlunoId = request.AlunoId;
            sugestao.PersonalId = request.PersonalId;
            sugestao.MetaId = request.MetaId;
            sugestao.Descricao = request.Descricao;
            sugestao.CaloriasAlvo = request.CaloriasAlvo;
            // A DataCriacao não é alterada na atualização

            _context.Entry(sugestao).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sugestao = await _context.SugestoesAlimentares.FindAsync(id);
            if (sugestao == null) return false;

            _context.SugestoesAlimentares.Remove(sugestao);
            await _context.SaveChangesAsync();
            return true;
        }

        private static SugestaoAlimentarResponseDTO MapToResponseDTO(SugestaoAlimentar s)
        {
            return new SugestaoAlimentarResponseDTO
            {
                Id = s.Id,
                AlunoId = s.AlunoId,
                NomeAluno = s.Aluno?.Usuario?.Nome ?? "Aluno não encontrado",
                PersonalId = s.PersonalId,
                NomePersonal = s.Personal?.Usuario?.Nome ?? "Personal não encontrado",
                MetaId = s.MetaId,
                Descricao = s.Descricao,       // <-- Faltava esta linha
                CaloriasAlvo = s.CaloriasAlvo, // <-- Faltava esta linha
                DataCriacao = s.DataCriacao
            };
        }
    }
}