using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventMaster.Migrations
{
    /// <inheritdoc />
    public partial class mssqllocal_migration_502 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_AspNetUsers_ClientId",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Events_EventId",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Organizers_OrganizerId",
                table: "Review");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Review",
                table: "Review");

            migrationBuilder.RenameTable(
                name: "Review",
                newName: "Reviews");

            migrationBuilder.RenameColumn(
                name: "PreferedCity",
                table: "Events",
                newName: "PreferredCity");

            migrationBuilder.RenameColumn(
                name: "PreferedCapacity",
                table: "Events",
                newName: "PreferredCapacity");

            migrationBuilder.RenameIndex(
                name: "IX_Review_OrganizerId",
                table: "Reviews",
                newName: "IX_Reviews_OrganizerId");

            migrationBuilder.RenameIndex(
                name: "IX_Review_EventId",
                table: "Reviews",
                newName: "IX_Reviews_EventId");

            migrationBuilder.RenameIndex(
                name: "IX_Review_ClientId",
                table: "Reviews",
                newName: "IX_Reviews_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_AspNetUsers_ClientId",
                table: "Reviews",
                column: "ClientId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Events_EventId",
                table: "Reviews",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Organizers_OrganizerId",
                table: "Reviews",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_AspNetUsers_ClientId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Events_EventId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Organizers_OrganizerId",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews");

            migrationBuilder.RenameTable(
                name: "Reviews",
                newName: "Review");

            migrationBuilder.RenameColumn(
                name: "PreferredCity",
                table: "Events",
                newName: "PreferedCity");

            migrationBuilder.RenameColumn(
                name: "PreferredCapacity",
                table: "Events",
                newName: "PreferedCapacity");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_OrganizerId",
                table: "Review",
                newName: "IX_Review_OrganizerId");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_EventId",
                table: "Review",
                newName: "IX_Review_EventId");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_ClientId",
                table: "Review",
                newName: "IX_Review_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Review",
                table: "Review",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_AspNetUsers_ClientId",
                table: "Review",
                column: "ClientId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Events_EventId",
                table: "Review",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Organizers_OrganizerId",
                table: "Review",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
