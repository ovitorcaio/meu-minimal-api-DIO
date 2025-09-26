using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace meu_minimal_api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminPasswordHash4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Administradores",
                keyColumn: "ID",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$rTj5v/d.p.q.r.s.t.u.v.w.x.y.z.A.B.C.D.E.F.G.H.I.J.K.L.M");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Administradores",
                keyColumn: "ID",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$jE2N9v.MLh3p.1l.jA9pI.m/lX.Z/j.X/j.X/j.X/j.X/j.X/j.X/j.");
        }
    }
}
