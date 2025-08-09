using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Types.Migrations
{
    /// <inheritdoc />
    public partial class Modificacionagregandocontrasenia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Contrasenia",
                table: "ConfiguracionesEmpresa",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Contrasenia",
                table: "ConfiguracionesEmpresa");
        }
    }
}
