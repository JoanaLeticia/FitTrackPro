namespace FitTrackPro.Api.DTOs
{
    public class PersonalResponseDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CREF { get; set; } = string.Empty;
        public string Especialidade { get; set; } = string.Empty;
    }
}