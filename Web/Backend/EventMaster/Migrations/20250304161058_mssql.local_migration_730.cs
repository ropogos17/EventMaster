using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventMaster.Migrations
{
    /// <inheritdoc />
    public partial class mssqllocal_migration_730 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Organizer_OrganizerId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Chat_Organizer_OrganizerId",
                table: "Chat");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Organizer_OrganizerId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_EventTypeOrganizer_Organizer_OrganizersId",
                table: "EventTypeOrganizer");

            migrationBuilder.DropForeignKey(
                name: "FK_Offer_Organizer_OrganizerId",
                table: "Offer");

            migrationBuilder.DropForeignKey(
                name: "FK_Organizer_AspNetUsers_UserId",
                table: "Organizer");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Organizer_OrganizerId",
                table: "Review");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Organizer",
                table: "Organizer");

            migrationBuilder.RenameTable(
                name: "Organizer",
                newName: "Organizers");

            migrationBuilder.RenameIndex(
                name: "IX_Organizer_UserId",
                table: "Organizers",
                newName: "IX_Organizers_UserId");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Events",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Organizers",
                table: "Organizers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organizers_OrganizerId",
                table: "AspNetUsers",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Chat_Organizers_OrganizerId",
                table: "Chat",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Organizers_OrganizerId",
                table: "Events",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventTypeOrganizer_Organizers_OrganizersId",
                table: "EventTypeOrganizer",
                column: "OrganizersId",
                principalTable: "Organizers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Offer_Organizers_OrganizerId",
                table: "Offer",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizers_AspNetUsers_UserId",
                table: "Organizers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Organizers_OrganizerId",
                table: "Review",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Organizers_OrganizerId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Chat_Organizers_OrganizerId",
                table: "Chat");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Organizers_OrganizerId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_EventTypeOrganizer_Organizers_OrganizersId",
                table: "EventTypeOrganizer");

            migrationBuilder.DropForeignKey(
                name: "FK_Offer_Organizers_OrganizerId",
                table: "Offer");

            migrationBuilder.DropForeignKey(
                name: "FK_Organizers_AspNetUsers_UserId",
                table: "Organizers");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Organizers_OrganizerId",
                table: "Review");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Organizers",
                table: "Organizers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Events");

            migrationBuilder.RenameTable(
                name: "Organizers",
                newName: "Organizer");

            migrationBuilder.RenameIndex(
                name: "IX_Organizers_UserId",
                table: "Organizer",
                newName: "IX_Organizer_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Organizer",
                table: "Organizer",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organizer_OrganizerId",
                table: "AspNetUsers",
                column: "OrganizerId",
                principalTable: "Organizer",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Chat_Organizer_OrganizerId",
                table: "Chat",
                column: "OrganizerId",
                principalTable: "Organizer",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Organizer_OrganizerId",
                table: "Events",
                column: "OrganizerId",
                principalTable: "Organizer",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EventTypeOrganizer_Organizer_OrganizersId",
                table: "EventTypeOrganizer",
                column: "OrganizersId",
                principalTable: "Organizer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Offer_Organizer_OrganizerId",
                table: "Offer",
                column: "OrganizerId",
                principalTable: "Organizer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Organizer_AspNetUsers_UserId",
                table: "Organizer",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Organizer_OrganizerId",
                table: "Review",
                column: "OrganizerId",
                principalTable: "Organizer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
