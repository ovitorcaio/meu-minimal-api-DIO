using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace meu_minimal_api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Administradores",
                keyColumn: "ID",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$jE2N9v.MLh3p.1l.jA9pI.m/lX.Z/j.X/j.X/j.X/j.X/j.X/j.X/j.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Administradores",
                keyColumn: "ID",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$4xG3yB.z2z2.z2z2.z2z2.u2.z2z2.z2z2.z2z2.z2z2.z2z2.z2z2.z2");
        }
    }
}
