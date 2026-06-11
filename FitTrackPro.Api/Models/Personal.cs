using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Api.Models
{
    [Table("Personais")]
    public class Personal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; } = null!;

        [Required(ErrorMessage = "O registro no CREF é obrigatório.")]
        [MaxLength(20)]
        public string CREF { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Especialidade { get; set; } = string.Empty;
    }
}