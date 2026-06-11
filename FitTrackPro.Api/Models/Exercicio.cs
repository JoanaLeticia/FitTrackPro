using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Exercicios")]
    public class Exercicio
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do exercício é obrigatório.")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O grupo muscular é obrigatório.")]
        [MaxLength(50)]
        public string GrupoMuscular { get; set; } = string.Empty;
    }
}