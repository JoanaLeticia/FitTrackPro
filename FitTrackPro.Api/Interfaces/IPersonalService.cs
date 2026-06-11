using System.Collections.Generic;
using System.Threading.Tasks;
using FitTrackPro.Api.DTOs;

namespace FitTrackPro.Api.Interfaces
{
    public interface IPersonalService
    {
        Task<IEnumerable<PersonalResponseDTO>> GetAllAsync();
        Task<PersonalResponseDTO?> GetByIdAsync(int id);
        Task<PersonalResponseDTO> CreateAsync(PersonalRequestDTO request);
        Task<bool> UpdateAsync(int id, PersonalRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}