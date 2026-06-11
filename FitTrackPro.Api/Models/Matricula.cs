using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Matriculas")]
    public class Matricula
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AlunoId { get; set; }

        [ForeignKey("AlunoId")]
        public Aluno Aluno { get; set; } = null!;

        [Required]
        public int PlanoId { get; set; }

        [ForeignKey("PlanoId")]
        public Plano Plano { get; set; } = null!;

        [Required]
        public int UnidadeId { get; set; }

        [ForeignKey("UnidadeId")]
        public Unidade Unidade { get; set; } = null!;

        [Required]
        public DateTime DataInicio { get; set; } = DateTime.Now;

        [MaxLength(20)]
        public string Status { get; set; } = "Ativa"; // Padrões: Ativa, Vencida, Cancelada
    }
}