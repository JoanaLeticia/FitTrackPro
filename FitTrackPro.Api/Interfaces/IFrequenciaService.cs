using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;

namespace FitTrackPro.Api.Interfaces
{
    public interface IFrequenciaService
    {
        Task<IEnumerable<FrequenciaResponseDTO>> GetAllAsync();
        Task<FrequenciaResponseDTO?> GetByIdAsync(int id);
        Task<FrequenciaResponseDTO> CreateAsync(FrequenciaRequestDTO request);
        Task<bool> UpdateAsync(int id, FrequenciaRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}