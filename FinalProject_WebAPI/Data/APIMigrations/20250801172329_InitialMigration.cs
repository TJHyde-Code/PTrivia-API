using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject_WebAPI.Data.APIMigrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MasterAnswers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Type = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterAnswers", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Proposals",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Question = table.Column<string>(type: "TEXT", nullable: false),
                    ProposalP1 = table.Column<string>(type: "TEXT", nullable: false),
                    ProposalP2 = table.Column<string>(type: "TEXT", nullable: false),
                    ProposalP3 = table.Column<string>(type: "TEXT", nullable: false),
                    ProposalP4 = table.Column<string>(type: "TEXT", nullable: false),
                    MasterAnswerID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proposals", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Proposals_MasterAnswers_MasterAnswerID",
                        column: x => x.MasterAnswerID,
                        principalTable: "MasterAnswers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Question1s",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Question = table.Column<string>(type: "TEXT", nullable: false),
                    Q1P1Answer = table.Column<string>(type: "TEXT", nullable: false),
                    Q1P2Answer = table.Column<string>(type: "TEXT", nullable: false),
                    Q1P3Answer = table.Column<string>(type: "TEXT", nullable: false),
                    MasterAnswerID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Question1s", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Question1s_MasterAnswers_MasterAnswerID",
                        column: x => x.MasterAnswerID,
                        principalTable: "MasterAnswers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Question2s",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Question = table.Column<string>(type: "TEXT", nullable: false),
                    Q2P1Answer = table.Column<string>(type: "TEXT", nullable: false),
                    Q2P2Answer = table.Column<string>(type: "TEXT", nullable: false),
                    MasterAnswerID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Question2s", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Question2s_MasterAnswers_MasterAnswerID",
                        column: x => x.MasterAnswerID,
                        principalTable: "MasterAnswers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Question3s",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Question = table.Column<string>(type: "TEXT", nullable: false),
                    Q3P1Answer = table.Column<string>(type: "TEXT", nullable: false),
                    MasterAnswerID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Question3s", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Question3s_MasterAnswers_MasterAnswerID",
                        column: x => x.MasterAnswerID,
                        principalTable: "MasterAnswers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Question5s",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Question = table.Column<string>(type: "TEXT", nullable: false),
                    Q5P1Answer = table.Column<string>(type: "TEXT", nullable: false),
                    Q5P2Answer = table.Column<string>(type: "TEXT", nullable: false),
                    Q5P3Answer = table.Column<string>(type: "TEXT", nullable: false),
                    Q5P4Answer = table.Column<string>(type: "TEXT", nullable: false),
                    MasterAnswerID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Question5s", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Question5s_MasterAnswers_MasterAnswerID",
                        column: x => x.MasterAnswerID,
                        principalTable: "MasterAnswers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Songs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Question = table.Column<string>(type: "TEXT", nullable: false),
                    SongAnswer = table.Column<string>(type: "TEXT", nullable: false),
                    MasterAnswerID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Songs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Songs_MasterAnswers_MasterAnswerID",
                        column: x => x.MasterAnswerID,
                        principalTable: "MasterAnswers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Proposals_MasterAnswerID",
                table: "Proposals",
                column: "MasterAnswerID");

            migrationBuilder.CreateIndex(
                name: "IX_Question1s_MasterAnswerID",
                table: "Question1s",
                column: "MasterAnswerID");

            migrationBuilder.CreateIndex(
                name: "IX_Question2s_MasterAnswerID",
                table: "Question2s",
                column: "MasterAnswerID");

            migrationBuilder.CreateIndex(
                name: "IX_Question3s_MasterAnswerID",
                table: "Question3s",
                column: "MasterAnswerID");

            migrationBuilder.CreateIndex(
                name: "IX_Question5s_MasterAnswerID",
                table: "Question5s",
                column: "MasterAnswerID");

            migrationBuilder.CreateIndex(
                name: "IX_Songs_MasterAnswerID",
                table: "Songs",
                column: "MasterAnswerID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Proposals");

            migrationBuilder.DropTable(
                name: "Question1s");

            migrationBuilder.DropTable(
                name: "Question2s");

            migrationBuilder.DropTable(
                name: "Question3s");

            migrationBuilder.DropTable(
                name: "Question5s");

            migrationBuilder.DropTable(
                name: "Songs");

            migrationBuilder.DropTable(
                name: "MasterAnswers");
        }
    }
}
