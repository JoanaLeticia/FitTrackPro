using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Unidades")]
    public class Unidade
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da unidade é obrigatório.")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CNPJ é obrigatório.")]
        [MaxLength(18)] // Formato: 00.000.000/0000-00
        public string CNPJ { get; set; } = string.Empty;

        [Required]
        public int EnderecoId { get; set; }

        [ForeignKey("EnderecoId")]
        public Endereco Endereco { get; set; } = null!;
    }
}