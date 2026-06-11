using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Alimentos")]
    public class Alimento
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string CodigoBarras { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome do alimento é obrigatório.")]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Calorias { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Proteinas { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Carboidratos { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Gorduras { get; set; }
    }
}