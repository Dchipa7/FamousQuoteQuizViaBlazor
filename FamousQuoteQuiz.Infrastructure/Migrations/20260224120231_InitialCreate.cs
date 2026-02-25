using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FamousQuoteQuiz.Infrastructure.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDisabled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    QuoteId = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    ProposedAuthor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SelectedAnswer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameAnswers_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GameAnswers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Quotes",
                columns: new[] { "Id", "Author", "Text" },
                values: new object[,]
                {
                    { 1, "Oscar Wilde", "Be yourself; everyone else is already taken." },
                    { 2, "Albert Einstein", "In the middle of difficulty lies opportunity." },
                    { 3, "René Descartes", "I think, therefore I am." },
                    { 4, "Franklin D. Roosevelt", "The only thing we have to fear is fear itself." },
                    { 5, "Neil Armstrong", "That's one small step for man, one giant leap for mankind." },
                    { 6, "Socrates", "The unexamined life is not worth living." },
                    { 7, "Mark Twain", "If you tell the truth, you don't have to remember anything." },
                    { 8, "John Lennon", "Life is what happens when you're busy making other plans." },
                    { 9, "Leonardo da Vinci", "Simplicity is the ultimate sophistication." },
                    { 10, "James Baldwin", "Not everything that is faced can be changed, but nothing can be changed until it is faced." }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "IsDisabled", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), false, "admin" },
                    { 2, new DateTime(2026, 2, 24, 0, 0, 0, 0, DateTimeKind.Utc), false, "testuser" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameAnswers_QuoteId",
                table: "GameAnswers",
                column: "QuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_GameAnswers_UserId",
                table: "GameAnswers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameAnswers");

            migrationBuilder.DropTable(
                name: "Quotes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
