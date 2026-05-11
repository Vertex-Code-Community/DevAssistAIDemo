using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DevAssistAIDemo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssistantSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystemInstruction = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    AllowedDomain = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    DefaultModelName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Temperature = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxOutputTokens = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistantSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PromptHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserPrompt = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    AssistantResponse = table.Column<string>(type: "nvarchar(max)", maxLength: 12000, nullable: false),
                    Domain = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    PromptTokens = table.Column<int>(type: "int", nullable: false),
                    CompletionTokens = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromptHistories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssistantSettings_IsActive",
                table: "AssistantSettings",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PromptHistories_CreatedAtUtc",
                table: "PromptHistories",
                column: "CreatedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssistantSettings");

            migrationBuilder.DropTable(
                name: "PromptHistories");
        }
    }
}
