using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Metas")]
    public class Meta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AlunoId { get; set; }

        [ForeignKey("AlunoId")]
        public Aluno Aluno { get; set; } = null!;

        [Required(ErrorMessage = "A descrição da meta é obrigatória.")]
        [MaxLength(200)]
        public string Descricao { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Em Andamento"; // Padrões: Em Andamento, Alcançada
    }
}