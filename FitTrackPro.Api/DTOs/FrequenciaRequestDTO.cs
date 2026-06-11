using System.ComponentModel.DataAnnotations;

namespace FitTrackPro.Api.DTOs
{
    public class FrequenciaRequestDTO
    {
        [Required(ErrorMessage = "O ID do aluno é obrigatório.")]
        public int AlunoId { get; set; }

        [Required(ErrorMessage = "O ID da unidade é obrigatório.")]
        public int UnidadeId { get; set; }
    }
}