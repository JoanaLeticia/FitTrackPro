using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Frequencias")]
    public class Frequencia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AlunoId { get; set; }

        [ForeignKey("AlunoId")]
        public Aluno Aluno { get; set; } = null!;

        [Required]
        public int UnidadeId { get; set; }

        [ForeignKey("UnidadeId")]
        public Unidade Unidade { get; set; } = null!;

        [Required]
        public DateTime DataHoraEntrada { get; set; } = DateTime.Now;
    }
}