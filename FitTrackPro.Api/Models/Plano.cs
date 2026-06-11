using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Planos")]
    public class Plano
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do plano é obrigatório.")]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Define precisão para valores financeiros
        public decimal Valor { get; set; }

        [Required]
        public int DuracaoMeses { get; set; }
    }
}