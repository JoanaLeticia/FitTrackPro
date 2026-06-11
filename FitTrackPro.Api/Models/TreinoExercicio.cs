using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("TreinoExercicios")]
    public class TreinoExercicio
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TreinoId { get; set; }

        [ForeignKey("TreinoId")]
        public Treino Treino { get; set; } = null!;

        [Required]
        public int ExercicioId { get; set; }

        [ForeignKey("ExercicioId")]
        public Exercicio Exercicio { get; set; } = null!;

        [Required]
        public int Series { get; set; }

        [Required]
        public int Repeticoes { get; set; }
    }
}