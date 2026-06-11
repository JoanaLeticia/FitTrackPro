using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("SugestoesAlimentares")]
    public class SugestaoAlimentar
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AlunoId { get; set; }
        [ForeignKey("AlunoId")]
        public Aluno Aluno { get; set; } = null!;

        [Required]
        public int PersonalId { get; set; }
        [ForeignKey("PersonalId")]
        public Personal Personal { get; set; } = null!;

        [Required]
        public int MetaId { get; set; }

        [ForeignKey("MetaId")]
        public Meta Meta { get; set; } = null!;

        [Required(ErrorMessage = "A descrição da sugestão é obrigatória.")]
        [MaxLength(200)]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public int CaloriasAlvo { get; set; }

        public DateTime DataCriacao { get; set; }
    }
}