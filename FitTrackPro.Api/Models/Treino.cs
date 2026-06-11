using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Treinos")]
    public class Treino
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

        [Required(ErrorMessage = "O nome do treino é obrigatório.")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public DateTime DataValidade { get; set; }
    }
}