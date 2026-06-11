namespace FitTrackPro.Api.DTOs
{
    public class AlunoResponseDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string ContatoEmergencia { get; set; } = string.Empty;
        public string ObjetivoPrincipal { get; set; } = string.Empty;
    }
}