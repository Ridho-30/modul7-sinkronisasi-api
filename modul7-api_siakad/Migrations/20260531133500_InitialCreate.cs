using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace modul7_api_siakad.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Mahasiswas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nim = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    ProgramStudi = table.Column<string>(type: "text", nullable: false),
                    MataKuliah = table.Column<string>(type: "text", nullable: false),
                    StatusAkademik = table.Column<string>(type: "text", nullable: false),
                    TerakhirDisinkron = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mahasiswas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataKeuangans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MahasiswaId = table.Column<int>(type: "integer", nullable: false),
                    NilaiUkt = table.Column<decimal>(type: "numeric", nullable: false),
                    StatusTagihan = table.Column<string>(type: "text", nullable: false),
                    TanggalJatuhTempo = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataKeuangans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataKeuangans_Mahasiswas_MahasiswaId",
                        column: x => x.MahasiswaId,
                        principalTable: "Mahasiswas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RiwayatPembayarans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DataKeuanganId = table.Column<int>(type: "integer", nullable: false),
                    JumlahBayar = table.Column<decimal>(type: "numeric", nullable: false),
                    TanggalBayar = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MetodePembayaran = table.Column<string>(type: "text", nullable: false),
                    Keterangan = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiwayatPembayarans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiwayatPembayarans_DataKeuangans_DataKeuanganId",
                        column: x => x.DataKeuanganId,
                        principalTable: "DataKeuangans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataKeuangans_MahasiswaId",
                table: "DataKeuangans",
                column: "MahasiswaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiwayatPembayarans_DataKeuanganId",
                table: "RiwayatPembayarans",
                column: "DataKeuanganId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiwayatPembayarans");

            migrationBuilder.DropTable(
                name: "DataKeuangans");

            migrationBuilder.DropTable(
                name: "Mahasiswas");
        }
    }
}
