using System;

namespace FitTrackPro.Api.DTOs
{
    public class TreinoResponseDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; } = string.Empty;
        public int PersonalId { get; set; }
        public string NomePersonal { get; set; } = string.Empty;
        public string NomeTreino { get; set; } = string.Empty;
        public DateTime DataValidade { get; set; }
    }
}