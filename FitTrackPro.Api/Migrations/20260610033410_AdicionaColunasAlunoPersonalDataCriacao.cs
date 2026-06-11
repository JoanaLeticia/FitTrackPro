using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrackPro.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaColunasAlunoPersonalDataCriacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AlunoId",
                table: "SugestoesAlimentares",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "SugestoesAlimentares",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "PersonalId",
                table: "SugestoesAlimentares",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesAlimentares_AlunoId",
                table: "SugestoesAlimentares",
                column: "AlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_SugestoesAlimentares_PersonalId",
                table: "SugestoesAlimentares",
                column: "PersonalId");

            migrationBuilder.AddForeignKey(
                name: "FK_SugestoesAlimentares_Alunos_AlunoId",
                table: "SugestoesAlimentares",
                column: "AlunoId",
                principalTable: "Alunos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SugestoesAlimentares_Personais_PersonalId",
                table: "SugestoesAlimentares",
                column: "PersonalId",
                principalTable: "Personais",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SugestoesAlimentares_Alunos_AlunoId",
                table: "SugestoesAlimentares");

            migrationBuilder.DropForeignKey(
                name: "FK_SugestoesAlimentares_Personais_PersonalId",
                table: "SugestoesAlimentares");

            migrationBuilder.DropIndex(
                name: "IX_SugestoesAlimentares_AlunoId",
                table: "SugestoesAlimentares");

            migrationBuilder.DropIndex(
                name: "IX_SugestoesAlimentares_PersonalId",
                table: "SugestoesAlimentares");

            migrationBuilder.DropColumn(
                name: "AlunoId",
                table: "SugestoesAlimentares");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "SugestoesAlimentares");

            migrationBuilder.DropColumn(
                name: "PersonalId",
                table: "SugestoesAlimentares");
        }
    }
}
