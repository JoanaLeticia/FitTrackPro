using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;

namespace FitTrackPro.Api.Interfaces
{
    public interface IAvaliacaoFisicaService
    {
        Task<IEnumerable<AvaliacaoFisicaResponseDTO>> GetAllAsync();
        Task<AvaliacaoFisicaResponseDTO?> GetByIdAsync(int id);
        Task<AvaliacaoFisicaResponseDTO> CreateAsync(AvaliacaoFisicaRequestDTO request);
        Task<bool> UpdateAsync(int id, AvaliacaoFisicaRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}