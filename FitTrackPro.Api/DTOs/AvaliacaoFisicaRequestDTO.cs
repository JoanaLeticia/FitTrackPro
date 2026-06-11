using System.ComponentModel.DataAnnotations;

namespace FitTrackPro.Api.DTOs
{
    public class AvaliacaoFisicaRequestDTO
    {
        [Required(ErrorMessage = "O ID do aluno é obrigatório.")]
        public int AlunoId { get; set; }

        [Required(ErrorMessage = "O ID do personal é obrigatório.")]
        public int PersonalId { get; set; }

        [Required(ErrorMessage = "O peso é obrigatório.")]
        public decimal Peso { get; set; }

        [Required(ErrorMessage = "O percentual de gordura é obrigatório.")]
        public decimal PercentualGordura { get; set; }
    }
}