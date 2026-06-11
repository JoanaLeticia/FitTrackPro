using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;

namespace FitTrackPro.Api.Interfaces
{
    public interface IMatriculaService
    {
        Task<IEnumerable<MatriculaResponseDTO>> GetAllAsync();
        Task<MatriculaResponseDTO?> GetByIdAsync(int id);
        Task<MatriculaResponseDTO> CreateAsync(MatriculaRequestDTO request);
        Task<bool> UpdateAsync(int id, MatriculaRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}