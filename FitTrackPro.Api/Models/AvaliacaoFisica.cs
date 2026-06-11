using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("AvaliacoesFisicas")]
    public class AvaliacaoFisica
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
        public DateTime DataAvaliacao { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Peso { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal PercentualGordura { get; set; }
    }
}