using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FairShift.WebAPI.Repository.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOnboardingRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventJoinRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedByUserId = table.Column<int>(type: "int", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventJoinRequest", x => x.Id);
                    table.CheckConstraint("CK_EventJoinRequest_Status", "[Status] IN (N'Pending', N'Approved', N'Rejected')");
                    table.ForeignKey(
                        name: "FK_EventJoinRequest_Event_EventId",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventJoinRequest_User_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventJoinRequest_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventProposal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Venue = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MatchingStrategy = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedByUserId = table.Column<int>(type: "int", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedEventId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventProposal", x => x.Id);
                    table.CheckConstraint("CK_EventProposal_DateOrder", "[EndDate] >= [StartDate]");
                    table.CheckConstraint("CK_EventProposal_MatchingStrategy", "[MatchingStrategy] IN (N'LeastLoaded', N'SkillPriority', N'FairnessBalanced')");
                    table.CheckConstraint("CK_EventProposal_Status", "[Status] IN (N'Pending', N'Approved', N'Rejected')");
                    table.ForeignKey(
                        name: "FK_EventProposal_Event_CreatedEventId",
                        column: x => x.CreatedEventId,
                        principalTable: "Event",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventProposal_User_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventProposal_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventJoinRequest_EventId_Status",
                table: "EventJoinRequest",
                columns: new[] { "EventId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EventJoinRequest_ReviewedByUserId",
                table: "EventJoinRequest",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EventJoinRequest_UserId",
                table: "EventJoinRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UX_EventJoinRequest_EventId_UserId_Pending",
                table: "EventJoinRequest",
                columns: new[] { "EventId", "UserId" },
                unique: true,
                filter: "[Status] IN (N'Pending')");

            migrationBuilder.CreateIndex(
                name: "IX_EventProposal_CreatedEventId",
                table: "EventProposal",
                column: "CreatedEventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventProposal_ReviewedByUserId",
                table: "EventProposal",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EventProposal_Status_CreatedAt",
                table: "EventProposal",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "UX_EventProposal_UserId_Pending",
                table: "EventProposal",
                column: "UserId",
                unique: true,
                filter: "[Status] IN (N'Pending')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventJoinRequest");

            migrationBuilder.DropTable(
                name: "EventProposal");
        }
    }
}
