using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OxyKit.Mail.Infrastructure.SqlServer.Migrations;

[DbContext(typeof(OxyKit.Mail.Infrastructure.ApplicationDbContext))]
[Migration("20261204143000_AddQueueCompositeIndexes")]
public partial class AddQueueCompositeIndexes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Messages_Status_CreatedAt",
            table: "Messages",
            columns: new[] { "Status", "CreatedAt" }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Messages_Status_ProcessingStartedAt",
            table: "Messages",
            columns: new[] { "Status", "ProcessingStartedAt" }
        );

        migrationBuilder.CreateIndex(
            name: "IX_Messages_Status_ScheduledFor_CreatedAt",
            table: "Messages",
            columns: new[] { "Status", "ScheduledFor", "CreatedAt" }
        );

        migrationBuilder.CreateIndex(
            name: "IX_MessageLogs_Status_LoggedAt",
            table: "MessageLogs",
            columns: new[] { "Status", "LoggedAt" }
        );
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_MessageLogs_Status_LoggedAt", table: "MessageLogs");
        migrationBuilder.DropIndex(
            name: "IX_Messages_Status_ScheduledFor_CreatedAt",
            table: "Messages"
        );
        migrationBuilder.DropIndex(
            name: "IX_Messages_Status_ProcessingStartedAt",
            table: "Messages"
        );
        migrationBuilder.DropIndex(name: "IX_Messages_Status_CreatedAt", table: "Messages");
    }
}
