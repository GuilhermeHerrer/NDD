using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NDD.Migrations
{
    /// <inheritdoc />
    public partial class AdiconarTabela : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Definitivos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Temporarios",
                table: "Temporarios");

            migrationBuilder.RenameTable(
                name: "Temporarios",
                newName: "Documento");

            migrationBuilder.AlterColumn<string>(
                name: "TipoDocumento",
                table: "Documento",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "TempoArmazenamento",
                table: "Documento",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Documento",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TipoArquivo",
                table: "Documento",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Documento",
                table: "Documento",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Documento",
                table: "Documento");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Documento");

            migrationBuilder.DropColumn(
                name: "TipoArquivo",
                table: "Documento");

            migrationBuilder.RenameTable(
                name: "Documento",
                newName: "Temporarios");

            migrationBuilder.AlterColumn<int>(
                name: "TipoDocumento",
                table: "Temporarios",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "TempoArmazenamento",
                table: "Temporarios",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Temporarios",
                table: "Temporarios",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Definitivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Caminho = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataCriacao = table.Column<DateOnly>(type: "date", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipoArquivo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipoDocumento = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Definitivos", x => x.Id);
                });
        }
    }
}
