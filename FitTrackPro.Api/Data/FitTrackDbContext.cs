using Microsoft.EntityFrameworkCore;
using FitTrackPro.Api.Models;
using System;
using System.Linq;

namespace FitTrackPro.Api.Data
{
    public class FitTrackDbContext : DbContext
    {
        public FitTrackDbContext(DbContextOptions<FitTrackDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<Personal> Personais { get; set; }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<Unidade> Unidades { get; set; }
        public DbSet<Plano> Planos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        public DbSet<AvaliacaoFisica> AvaliacoesFisicas { get; set; }
        public DbSet<Meta> Metas { get; set; }
        public DbSet<Treino> Treinos { get; set; }
        public DbSet<Exercicio> Exercicios { get; set; }
        public DbSet<TreinoExercicio> TreinoExercicios { get; set; }
        public DbSet<Frequencia> Frequencias { get; set; }
        public DbSet<SugestaoAlimentar> SugestoesAlimentares { get; set; }
        public DbSet<Alimento> Alimentos { get; set; }
        public DbSet<SugestaoAlimento> SugestaoAlimentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Desabilita a exclusão em cascata globalmente
            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // 2. SEED: Carga Inicial de Planos
            modelBuilder.Entity<Plano>().HasData(
                new Plano { Id = 1, Nome = "Plano Mensal", Valor = 119.90m, DuracaoMeses = 1 },
                new Plano { Id = 2, Nome = "Plano Trimestral", Valor = 299.70m, DuracaoMeses = 3 },
                new Plano { Id = 3, Nome = "Plano Anual", Valor = 999.00m, DuracaoMeses = 12 }
            );

            // 3. SEED: Carga Inicial de Exercícios
            modelBuilder.Entity<Exercicio>().HasData(
                new Exercicio { Id = 1, Nome = "Supino Reto", GrupoMuscular = "Peito" },
                new Exercicio { Id = 2, Nome = "Agachamento Livre", GrupoMuscular = "Pernas" },
                new Exercicio { Id = 3, Nome = "Puxada Frente (Pulley)", GrupoMuscular = "Costas" },
                new Exercicio { Id = 4, Nome = "Desenvolvimento com Halteres", GrupoMuscular = "Ombros" },
                new Exercicio { Id = 5, Nome = "Rosca Direta", GrupoMuscular = "Braços" }
            );

            // 4. SEED: Usuário Administrador Padrão (Senha fictícia em texto limpo para o ambiente de testes acadêmico)
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    Nome = "Administrador Geral",
                    Email = "admin@fittrack.com",
                    SenhaHash = "Admin123!",
                    CPF = "000.000.000-00",
                    DataNascimento = new DateTime(2000, 1, 1),
                    DataCadastro = new DateTime(2026, 1, 1),
                    Ativo = true
                }
            );

            // Perfil do Administrador vinculado ao Usuário ID 1
            modelBuilder.Entity<Administrador>().HasData(
                new Administrador { Id = 1, UsuarioId = 1, Cargo = "Coordenador Geral" }
            );
        }
    }
}