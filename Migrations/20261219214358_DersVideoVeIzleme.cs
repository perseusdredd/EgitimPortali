using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EgitimPortali.Migrations
{
    /// <inheritdoc />
    public partial class DersVideoVeIzleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VideoYolu",
                table: "Dersler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DersIzlemeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KayitId = table.Column<int>(type: "int", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersIzlemeleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DersIzlemeleri_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersIzlemeleri_Kayitlar_KayitId",
                        column: x => x.KayitId,
                        principalTable: "Kayitlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DersIzlemeleri_DersId",
                table: "DersIzlemeleri",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_DersIzlemeleri_KayitId_DersId",
                table: "DersIzlemeleri",
                columns: new[] { "KayitId", "DersId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DersIzlemeleri");

            migrationBuilder.DropColumn(
                name: "VideoYolu",
                table: "Dersler");
        }
    }
}
