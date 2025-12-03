using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NGHIENCUUKHOAHOC.Data.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTaoDuLieu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CanBo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChucVu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrinhDo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DonVi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioNghienCuuKhoaHoc = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanBo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CongBo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCongBo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamCongBo = table.Column<int>(type: "int", nullable: false),
                    LoaiTapChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChiSoKhoaHoc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongBo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GiaoTrinh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenGiaoTrinh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiTaiLieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamBienSoan = table.Column<int>(type: "int", nullable: false),
                    TinhTrangXuatBan = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoTrinh", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SangChe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenSangChe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaSo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhamViBaoHo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SangChe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TienDoGiaoTrinh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaoTrinhId = table.Column<int>(type: "int", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MocTienDo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhanTramHoanThanh = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TienDoGiaoTrinh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TienDoGiaoTrinh_GiaoTrinh_GiaoTrinhId",
                        column: x => x.GiaoTrinhId,
                        principalTable: "GiaoTrinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DongGopTacGia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CanBoId = table.Column<int>(type: "int", nullable: false),
                    GiaoTrinhId = table.Column<int>(type: "int", nullable: true),
                    CongBoId = table.Column<int>(type: "int", nullable: true),
                    SangCheId = table.Column<int>(type: "int", nullable: true),
                    TyLeDongGop = table.Column<double>(type: "float", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DongGopTacGia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DongGopTacGia_CanBo_CanBoId",
                        column: x => x.CanBoId,
                        principalTable: "CanBo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DongGopTacGia_CongBo_CongBoId",
                        column: x => x.CongBoId,
                        principalTable: "CongBo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DongGopTacGia_GiaoTrinh_GiaoTrinhId",
                        column: x => x.GiaoTrinhId,
                        principalTable: "GiaoTrinh",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DongGopTacGia_SangChe_SangCheId",
                        column: x => x.SangCheId,
                        principalTable: "SangChe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DongGopTacGia_CanBoId",
                table: "DongGopTacGia",
                column: "CanBoId");

            migrationBuilder.CreateIndex(
                name: "IX_DongGopTacGia_CongBoId",
                table: "DongGopTacGia",
                column: "CongBoId");

            migrationBuilder.CreateIndex(
                name: "IX_DongGopTacGia_GiaoTrinhId",
                table: "DongGopTacGia",
                column: "GiaoTrinhId");

            migrationBuilder.CreateIndex(
                name: "IX_DongGopTacGia_SangCheId",
                table: "DongGopTacGia",
                column: "SangCheId");

            migrationBuilder.CreateIndex(
                name: "IX_TienDoGiaoTrinh_GiaoTrinhId",
                table: "TienDoGiaoTrinh",
                column: "GiaoTrinhId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DongGopTacGia");

            migrationBuilder.DropTable(
                name: "TienDoGiaoTrinh");

            migrationBuilder.DropTable(
                name: "CanBo");

            migrationBuilder.DropTable(
                name: "CongBo");

            migrationBuilder.DropTable(
                name: "SangChe");

            migrationBuilder.DropTable(
                name: "GiaoTrinh");
        }
    }
}
