using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationService.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. ВСЕГДА сначала создаем таблицы

            // Создаем таблицу Resumes
            migrationBuilder.CreateTable(
                name: "Resumes",
                schema: "application",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    About = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", x => x.Id);
                    table.UniqueConstraint("AK_Resumes_UserId", x => x.UserId);
                });

            // 2. Создаем таблицу JobApplications
            migrationBuilder.CreateTable(
                name: "JobApplications",
                schema: "application",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    JobSeekerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CoverLetter = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    AppliedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplications", x => x.Id);
                    // Внешний ключ будет добавлен отдельно
                });

            // 3. ТЕПЕРЬ добавляем внешний ключ
            migrationBuilder.AddForeignKey(
                name: "FK_JobApplications_Resumes_JobSeekerId",
                schema: "application",
                table: "JobApplications",
                column: "JobSeekerId",
                principalSchema: "application",
                principalTable: "Resumes",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            // 4. И ТОЛЬКО ПОТОМ создаем индексы
            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_AppliedAt",
                schema: "application",
                table: "JobApplications",
                column: "AppliedAt");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_JobId",
                schema: "application",
                table: "JobApplications",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_JobSeekerId",
                schema: "application",
                table: "JobApplications",
                column: "JobSeekerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplications_Resumes_JobSeekerId",
                schema: "application",
                table: "JobApplications");

            migrationBuilder.DropTable(
                name: "Resumes",
                schema: "application");

            migrationBuilder.DropIndex(
                name: "IX_JobApplications_AppliedAt",
                schema: "application",
                table: "JobApplications");

            migrationBuilder.DropIndex(
                name: "IX_JobApplications_JobId",
                schema: "application",
                table: "JobApplications");

            migrationBuilder.DropIndex(
                name: "IX_JobApplications_JobSeekerId",
                schema: "application",
                table: "JobApplications");
        }
    }
}
