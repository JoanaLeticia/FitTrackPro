using System;
using System.ComponentModel.DataAnnotations;

namespace FitTrackPro.Api.DTOs
{
    public class TreinoRequestDTO
    {
        [Required(ErrorMessage = "O ID do aluno é obrigatório.")]
        public int AlunoId { get; set; }

        [Required(ErrorMessage = "O ID do personal é obrigatório.")]
        public int PersonalId { get; set; }

        [Required(ErrorMessage = "O nome do treino é obrigatório.")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public DateTime DataValidade { get; set; }
    }
}