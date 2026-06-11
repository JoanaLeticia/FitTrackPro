using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FitTrackPro.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataAcademia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Exercicios",
                columns: new[] { "Id", "GrupoMuscular", "Nome" },
                values: new object[,]
                {
                    { 1, "Peito", "Supino Reto" },
                    { 2, "Pernas", "Agachamento Livre" },
                    { 3, "Costas", "Puxada Frente (Pulley)" },
                    { 4, "Ombros", "Desenvolvimento com Halteres" },
                    { 5, "Braços", "Rosca Direta" }
                });

            migrationBuilder.InsertData(
                table: "Planos",
                columns: new[] { "Id", "DuracaoMeses", "Nome", "Valor" },
                values: new object[,]
                {
                    { 1, 1, "Plano Mensal", 119.90m },
                    { 2, 3, "Plano Trimestral", 299.70m },
                    { 3, 12, "Plano Anual", 999.00m }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Ativo", "CPF", "DataCadastro", "DataNascimento", "Email", "Nome", "SenhaHash" },
                values: new object[] { 1, true, "000.000.000-00", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@fittrack.com", "Administrador Geral", "Admin123!" });

            migrationBuilder.InsertData(
                table: "Administradores",
                columns: new[] { "Id", "Cargo", "UsuarioId" },
                values: new object[] { 1, "Coordenador Geral", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Administradores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Exercicios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Exercicios",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Exercicios",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Exercicios",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Exercicios",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Planos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Planos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Planos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
