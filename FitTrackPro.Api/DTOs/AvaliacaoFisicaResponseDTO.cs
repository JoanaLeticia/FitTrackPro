using System;

namespace FitTrackPro.Api.DTOs
{
    public class AvaliacaoFisicaResponseDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; } = string.Empty;
        public int PersonalId { get; set; }
        public string NomePersonal { get; set; } = string.Empty;
        public DateTime DataAvaliacao { get; set; }
        public decimal Peso { get; set; }
        public decimal PercentualGordura { get; set; }
    }
}