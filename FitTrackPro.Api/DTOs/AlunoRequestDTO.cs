using System.ComponentModel.DataAnnotations;

namespace FitTrackPro.Api.DTOs
{
    public class AlunoRequestDTO
    {
        [Required(ErrorMessage = "O ID do usuário base é obrigatório.")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [MaxLength(20)]
        public string Telefone { get; set; } = string.Empty;

        [MaxLength(20)]
        public string ContatoEmergencia { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ObjetivoPrincipal { get; set; } = string.Empty;
    }
}