using System;

namespace FitTrackPro.Api.DTOs
{
    public class FrequenciaResponseDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; } = string.Empty;
        public int UnidadeId { get; set; }
        public string NomeUnidade { get; set; } = string.Empty;
        public DateTime DataHoraEntrada { get; set; }
    }
}