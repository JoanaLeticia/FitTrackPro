using System.ComponentModel.DataAnnotations;

namespace FitTrackPro.Api.DTOs
{
    public class SugestaoAlimentarRequestDTO
    {
        [Required(ErrorMessage = "O ID do aluno é obrigatório.")]
        public int AlunoId { get; set; }

        [Required(ErrorMessage = "O ID do personal é obrigatório.")]
        public int PersonalId { get; set; }

        [Required(ErrorMessage = "O ID da meta é obrigatório.")]
        public int MetaId { get; set; }

        [Required(ErrorMessage = "A descrição da sugestão é obrigatória.")]
        [MaxLength(200, ErrorMessage = "A descrição da sugestão não pode exceder 200 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "As calorias alvo são obrigatórias.")]
        [Range(1, int.MaxValue, ErrorMessage = "As calorias alvo devem ser um número positivo.")]
        public int CaloriasAlvo { get; set; }
    }
}