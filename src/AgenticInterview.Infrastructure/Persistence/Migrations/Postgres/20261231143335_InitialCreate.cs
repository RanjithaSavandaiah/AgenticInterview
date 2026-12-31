using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AgenticInterview.Infrastructure.Persistence.Migrations.Postgres;

/// <inheritdoc />
public partial class _20261231143335_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Candidates",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ResumeText = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Candidates", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DataProtectionKeys",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FriendlyName = table.Column<string>(type: "text", nullable: true),
                Xml = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "JobDescriptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                DescriptionText = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobDescriptions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Questions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Content = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                Type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Difficulty = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Topic = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Questions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                Role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Tier = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                SubscriptionExpiresAt = table.Column<long>(type: "bigint", nullable: true),
                InterviewsUsedToday = table.Column<int>(type: "integer", nullable: false),
                LastInterviewDate = table.Column<DateOnly>(type: "date", nullable: false),
                CreatedAtUtc = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Interviews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                CandidateProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                JobDescriptionId = table.Column<Guid>(type: "uuid", nullable: false),
                Configuration_DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                Configuration_StrikeLimit = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                StartedAtUtc = table.Column<long>(type: "bigint", nullable: true),
                EndedAtUtc = table.Column<long>(type: "bigint", nullable: true),
                TerminationReason = table.Column<string>(type: "text", nullable: true),
                Evaluation_TechnicalScore = table.Column<int>(type: "integer", nullable: true),
                Evaluation_BehavioralScore = table.Column<int>(type: "integer", nullable: true),
                Evaluation_Recommendation = table.Column<string>(type: "text", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Interviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_Interviews_Candidates_CandidateProfileId",
                    column: x => x.CandidateProfileId,
                    principalTable: "Candidates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Interviews_JobDescriptions_JobDescriptionId",
                    column: x => x.JobDescriptionId,
                    principalTable: "JobDescriptions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Interviews_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProctoringIncidents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                OccurredAtUtc = table.Column<long>(type: "bigint", nullable: false),
                Analysis = table.Column<string>(type: "text", nullable: true),
                InterviewSessionId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProctoringIncidents", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProctoringIncidents_Interviews_InterviewSessionId",
                    column: x => x.InterviewSessionId,
                    principalTable: "Interviews",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TranscriptEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Speaker = table.Column<string>(type: "text", nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                OccurredAtUtc = table.Column<long>(type: "bigint", nullable: false),
                Audience = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                InterviewSessionId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TranscriptEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_TranscriptEntries_Interviews_InterviewSessionId",
                    column: x => x.InterviewSessionId,
                    principalTable: "Interviews",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_CandidateProfileId",
            table: "Interviews",
            column: "CandidateProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_JobDescriptionId",
            table: "Interviews",
            column: "JobDescriptionId");

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_Status",
            table: "Interviews",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Interviews_UserId",
            table: "Interviews",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ProctoringIncidents_InterviewSessionId",
            table: "ProctoringIncidents",
            column: "InterviewSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_TranscriptEntries_InterviewSessionId",
            table: "TranscriptEntries",
            column: "InterviewSessionId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DataProtectionKeys");

        migrationBuilder.DropTable(
            name: "ProctoringIncidents");

        migrationBuilder.DropTable(
            name: "Questions");

        migrationBuilder.DropTable(
            name: "TranscriptEntries");

        migrationBuilder.DropTable(
            name: "Interviews");

        migrationBuilder.DropTable(
            name: "Candidates");

        migrationBuilder.DropTable(
            name: "JobDescriptions");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
