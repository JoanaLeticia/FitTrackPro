using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;

namespace FitTrackPro.Api.Interfaces
{
    public interface ISugestaoAlimentarService
    {
        Task<IEnumerable<SugestaoAlimentarResponseDTO>> GetAllAsync();
        Task<SugestaoAlimentarResponseDTO?> GetByIdAsync(int id);
        Task<SugestaoAlimentarResponseDTO> CreateAsync(SugestaoAlimentarRequestDTO request);
        Task<bool> UpdateAsync(int id, SugestaoAlimentarRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}