using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1_Sozial_Media02.Migrations
{
    /// <inheritdoc />
    public partial class _02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Peep",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Term = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Peep", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Userame = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    EMail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Registration = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Guid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordSalt = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chirp",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(123)", maxLength: 123, nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    CPostingDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chirp", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Chirp_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChirpPeep",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChirpID = table.Column<int>(type: "int", nullable: false),
                    PeepID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChirpPeep", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ChirpPeep_Chirp_ChirpID",
                        column: x => x.ChirpID,
                        principalTable: "Chirp",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChirpPeep_Peep_PeepID",
                        column: x => x.PeepID,
                        principalTable: "Peep",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserChirpLike",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ChirpId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserChirpLike", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserChirpLike_Chirp_ChirpId",
                        column: x => x.ChirpId,
                        principalTable: "Chirp",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserChirpLike_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Chirp_UserID",
                table: "Chirp",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ChirpPeep_ChirpID",
                table: "ChirpPeep",
                column: "ChirpID");

            migrationBuilder.CreateIndex(
                name: "IX_ChirpPeep_PeepID",
                table: "ChirpPeep",
                column: "PeepID");

            migrationBuilder.CreateIndex(
                name: "IX_UserChirpLike_ChirpId",
                table: "UserChirpLike",
                column: "ChirpId");

            migrationBuilder.CreateIndex(
                name: "IX_UserChirpLike_UserID",
                table: "UserChirpLike",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChirpPeep");

            migrationBuilder.DropTable(
                name: "UserChirpLike");

            migrationBuilder.DropTable(
                name: "Peep");

            migrationBuilder.DropTable(
                name: "Chirp");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
