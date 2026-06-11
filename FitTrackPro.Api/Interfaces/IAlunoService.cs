using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;

namespace FitTrackPro.Api.Interfaces
{
    public interface IAlunoService
    {
        Task<IEnumerable<AlunoResponseDTO>> GetAllAsync();
        Task<AlunoResponseDTO?> GetByIdAsync(int id);
        Task<AlunoResponseDTO> CreateAsync(AlunoRequestDTO request);
        Task<bool> UpdateAsync(int id, AlunoRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}