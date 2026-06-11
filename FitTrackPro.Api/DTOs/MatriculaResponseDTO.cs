using System;

namespace FitTrackPro.Api.DTOs
{
    public class MatriculaResponseDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; } = string.Empty;
        public int PlanoId { get; set; }
        public string NomePlano { get; set; } = string.Empty;
        public decimal ValorPlano { get; set; }
        public int UnidadeId { get; set; }
        public string NomeUnidade { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}