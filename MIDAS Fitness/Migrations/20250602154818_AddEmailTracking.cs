using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MIDAS_Fitness.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmailTrackingEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackingId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RecipientEmail = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EmailType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LinkId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTrackingEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailTrackingLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackingId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LinkId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OriginalUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTrackingLinks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailTrackingEvents_RecipientEmail",
                table: "EmailTrackingEvents",
                column: "RecipientEmail");

            migrationBuilder.CreateIndex(
                name: "IX_EmailTrackingEvents_TrackingId",
                table: "EmailTrackingEvents",
                column: "TrackingId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailTrackingLinks_LinkId",
                table: "EmailTrackingLinks",
                column: "LinkId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailTrackingLinks_TrackingId",
                table: "EmailTrackingLinks",
                column: "TrackingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailTrackingEvents");

            migrationBuilder.DropTable(
                name: "EmailTrackingLinks");
        }
    }
}
