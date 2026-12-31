using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AgenticInterview.Infrastructure.Persistence.Migrations.Postgres;

/// <inheritdoc />
public partial class _20261231153705_AddCoaching : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Interviews_UserId",
            table: "Interviews");

        migrationBuilder.AddColumn<int>(
            name: "SpokenSeconds",
            table: "TranscriptEntries",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Configuration_Focus",
            table: "Interviews",
            type: "character varying(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Mixed");

        migrationBuilder.AddColumn<string>(
            name: "Configuration_Length",
            table: "Interviews",
            type: "character varying(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Full");

        migrationBuilder.AddColumn<string>(
            name: "Configuration_Level",
            table: "Interviews",
            type: "character varying(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Mid");

        migrationBuilder.AddColumn<string>(
            name: "Configuration_Mode",
            table: "Interviews",
            type: "character varying(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Exam");

        migrationBuilder.AddColumn<string>(
            name: "Configuration_Style",
            table: "Interviews",
            type: "character varying(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Friendly");

        migrationBuilder.AddColumn<Guid>(
            name: "RequestId",
            table: "Interviews",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "AnswerReviews",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Number = table.Column<int>(type: "integer", nullable: false),
                Question = table.Column<string>(type: "text", nullable: false),
                Answer = table.Column<string>(type: "text", nullable: false),
                Score = table.Column<int>(type: "integer", nullable: false),
                Feedback = table.Column<string>(type: "text", nullable: false),
                Quote = table.Column<string>(type: "text", nullable: true),
                StrongerAnswer = table.Column<string>(type: "text", nullable: false),
                InterviewSessionId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnswerReviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_AnswerReviews_Interviews_InterviewSessionId",
                    column: x => x.InterviewSessionId,
                    principalTable: "Interviews",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "LearningPoints",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Text = table.Column<string>(type: "text", nullable: false),
                InterviewSessionId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LearningPoints", x => x.Id);
                table.ForeignKey(
                    name: "FK_LearningPoints_Interviews_InterviewSessionId",
                    column: x => x.InterviewSessionId,
                    principalTable: "Interviews",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_CreatedAtUtc",
            table: "Interviews",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_UserId_CreatedAtUtc",
            table: "Interviews",
            columns: new[] { "UserId", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_UserId_RequestId",
            table: "Interviews",
            columns: new[] { "UserId", "RequestId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AnswerReviews_InterviewSessionId",
            table: "AnswerReviews",
            column: "InterviewSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_LearningPoints_InterviewSessionId",
            table: "LearningPoints",
            column: "InterviewSessionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AnswerReviews");

        migrationBuilder.DropTable(
            name: "LearningPoints");

        migrationBuilder.DropIndex(
            name: "IX_Interviews_CreatedAtUtc",
            table: "Interviews");

        migrationBuilder.DropIndex(
            name: "IX_Interviews_UserId_CreatedAtUtc",
            table: "Interviews");

        migrationBuilder.DropIndex(
            name: "IX_Interviews_UserId_RequestId",
            table: "Interviews");

        migrationBuilder.DropColumn(
            name: "SpokenSeconds",
            table: "TranscriptEntries");

        migrationBuilder.DropColumn(
            name: "Configuration_Focus",
            table: "Interviews");

        migrationBuilder.DropColumn(
            name: "Configuration_Length",
            table: "Interviews");

        migrationBuilder.DropColumn(
            name: "Configuration_Level",
            table: "Interviews");

        migrationBuilder.DropColumn(
            name: "Configuration_Mode",
            table: "Interviews");

        migrationBuilder.DropColumn(
            name: "Configuration_Style",
            table: "Interviews");

        migrationBuilder.DropColumn(
            name: "RequestId",
            table: "Interviews");

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_UserId",
            table: "Interviews",
            column: "UserId");
    }
}
