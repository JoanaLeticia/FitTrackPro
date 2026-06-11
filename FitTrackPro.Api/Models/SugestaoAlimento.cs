using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("SugestaoAlimentos")]
    public class SugestaoAlimento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SugestaoAlimentarId { get; set; }

        [ForeignKey("SugestaoAlimentarId")]
        public SugestaoAlimentar SugestaoAlimentar { get; set; } = null!;

        [Required]
        public int AlimentoId { get; set; }

        [ForeignKey("AlimentoId")]
        public Alimento Alimento { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal QuantidadeGramas { get; set; }
    }
}