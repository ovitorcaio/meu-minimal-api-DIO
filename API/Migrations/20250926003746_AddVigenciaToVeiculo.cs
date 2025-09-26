using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace meu_minimal_api.Migrations
{
    /// <inheritdoc />
    public partial class AddVigenciaToVeiculo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotivoExclusao",
                table: "Veiculos",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VigenciaFinal",
                table: "Veiculos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VigenciaInicial",
                table: "Veiculos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotivoExclusao",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "VigenciaFinal",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "VigenciaInicial",
                table: "Veiculos");
        }
    }
}
