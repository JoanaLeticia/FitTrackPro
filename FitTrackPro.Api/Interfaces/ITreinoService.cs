using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;

namespace FitTrackPro.Api.Interfaces
{
    public interface ITreinoService
    {
        Task<IEnumerable<TreinoResponseDTO>> GetAllAsync();
        Task<TreinoResponseDTO?> GetByIdAsync(int id);
        Task<TreinoResponseDTO> CreateAsync(TreinoRequestDTO request);
        Task<bool> UpdateAsync(int id, TreinoRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}