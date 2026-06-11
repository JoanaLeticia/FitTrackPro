using System;

namespace FitTrackPro.Api.DTOs
{
    public class SugestaoAlimentarResponseDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; } = string.Empty;
        public int PersonalId { get; set; }
        public string NomePersonal { get; set; } = string.Empty;
        public int MetaId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int CaloriasAlvo { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}