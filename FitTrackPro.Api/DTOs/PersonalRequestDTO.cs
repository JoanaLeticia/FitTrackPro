using System.ComponentModel.DataAnnotations;

namespace FitTrackPro.Api.DTOs
{
    public class PersonalRequestDTO
    {
        [Required(ErrorMessage = "O ID do usuário base é obrigatório.")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "O registro no CREF é obrigatório.")]
        [MaxLength(20)]
        public string CREF { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Especialidade { get; set; } = string.Empty;
    }
}