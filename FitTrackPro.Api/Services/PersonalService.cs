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
    public class PersonalService : IPersonalService
    {
        private readonly FitTrackDbContext _context;

        public PersonalService(FitTrackDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PersonalResponseDTO>> GetAllAsync()
        {
            var personais = await _context.Personais
                .Include(p => p.Usuario)
                .ToListAsync();

            return personais.Select(MapToResponseDTO);
        }

        public async Task<PersonalResponseDTO?> GetByIdAsync(int id)
        {
            var personal = await _context.Personais
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (personal == null) return null;

            return MapToResponseDTO(personal);
        }

        public async Task<PersonalResponseDTO> CreateAsync(PersonalRequestDTO request)
        {
            var personal = new Personal
            {
                UsuarioId = request.UsuarioId,
                CREF = request.CREF,
                Especialidade = request.Especialidade
            };

            _context.Personais.Add(personal);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(personal.Id) ?? MapToResponseDTO(personal);
        }

        public async Task<bool> UpdateAsync(int id, PersonalRequestDTO request)
        {
            var personal = await _context.Personais.FindAsync(id);
            if (personal == null) return false;

            personal.UsuarioId = request.UsuarioId;
            personal.CREF = request.CREF;
            personal.Especialidade = request.Especialidade;

            _context.Entry(personal).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var personal = await _context.Personais.FindAsync(id);
            if (personal == null) return false;

            _context.Personais.Remove(personal);
            await _context.SaveChangesAsync();
            return true;
        }

        private static PersonalResponseDTO MapToResponseDTO(Personal p)
        {
            return new PersonalResponseDTO
            {
                Id = p.Id,
                UsuarioId = p.UsuarioId,
                Nome = p.Usuario?.Nome ?? "Usuário não encontrado",
                Email = p.Usuario?.Email ?? "Sem E-mail",
                CREF = p.CREF,
                Especialidade = p.Especialidade
            };
        }
    }
}