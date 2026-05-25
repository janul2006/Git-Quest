using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GitQuest.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSkillDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SkillNodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    XpReward = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillNodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "XpLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<int>(type: "integer", nullable: false),
                    Source = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XpLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_XpLogs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SkillDependencies",
                columns: table => new
                {
                    ParentSkillId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChildSkillId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillDependencies", x => new { x.ParentSkillId, x.ChildSkillId });
                    table.CheckConstraint("CK_SkillDependencies_NoSelfDependency", "\"ParentSkillId\" <> \"ChildSkillId\"");
                    table.ForeignKey(
                        name: "FK_SkillDependencies_SkillNodes_ChildSkillId",
                        column: x => x.ChildSkillId,
                        principalTable: "SkillNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillDependencies_SkillNodes_ParentSkillId",
                        column: x => x.ParentSkillId,
                        principalTable: "SkillNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserSkillProgress",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SkillId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsUnlocked = table.Column<bool>(type: "boolean", nullable: false),
                    UnlockedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSkillProgress", x => new { x.UserId, x.SkillId });
                    table.ForeignKey(
                        name: "FK_UserSkillProgress_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserSkillProgress_SkillNodes_SkillId",
                        column: x => x.SkillId,
                        principalTable: "SkillNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "SkillNodes",
                columns: new[] { "Id", "Category", "Description", "IsActive", "Name", "XpReward" },
                values: new object[,]
                {
                    { new Guid("0a8f9a42-f91f-40f3-9028-73d8381e19d5"), "Git", "Understand repositories, commits, and working tree status.", true, "Git Basics", 50 },
                    { new Guid("3ae1153d-f178-4185-b8dd-f1499dbabcca"), "Collaboration", "Review changes and respond to feedback.", true, "Code Review", 125 },
                    { new Guid("5ba7d7f4-0e10-4396-b761-750f635450af"), "Collaboration", "Open pull requests and prepare changes for review.", true, "Pull Requests", 100 },
                    { new Guid("dc69f5b9-c05d-40bb-8494-3436b79fbb17"), "Git", "Create and switch branches for isolated work.", true, "Branching", 75 }
                });

            migrationBuilder.InsertData(
                table: "SkillDependencies",
                columns: new[] { "ChildSkillId", "ParentSkillId" },
                values: new object[,]
                {
                    { new Guid("dc69f5b9-c05d-40bb-8494-3436b79fbb17"), new Guid("0a8f9a42-f91f-40f3-9028-73d8381e19d5") },
                    { new Guid("3ae1153d-f178-4185-b8dd-f1499dbabcca"), new Guid("5ba7d7f4-0e10-4396-b761-750f635450af") },
                    { new Guid("5ba7d7f4-0e10-4396-b761-750f635450af"), new Guid("dc69f5b9-c05d-40bb-8494-3436b79fbb17") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SkillDependencies_ChildSkillId",
                table: "SkillDependencies",
                column: "ChildSkillId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillDependencies_ParentSkillId",
                table: "SkillDependencies",
                column: "ParentSkillId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillNodes_Category",
                table: "SkillNodes",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_SkillNodes_IsActive",
                table: "SkillNodes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SkillNodes_Name",
                table: "SkillNodes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSkillProgress_IsUnlocked",
                table: "UserSkillProgress",
                column: "IsUnlocked");

            migrationBuilder.CreateIndex(
                name: "IX_UserSkillProgress_SkillId",
                table: "UserSkillProgress",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSkillProgress_UserId",
                table: "UserSkillProgress",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_XpLogs_CreatedAt",
                table: "XpLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_XpLogs_Source",
                table: "XpLogs",
                column: "Source");

            migrationBuilder.CreateIndex(
                name: "IX_XpLogs_UserId",
                table: "XpLogs",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SkillDependencies");

            migrationBuilder.DropTable(
                name: "UserSkillProgress");

            migrationBuilder.DropTable(
                name: "XpLogs");

            migrationBuilder.DropTable(
                name: "SkillNodes");
        }
    }
}
