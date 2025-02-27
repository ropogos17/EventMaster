using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventMaster.Migrations
{
    /// <inheritdoc />
    public partial class mssqllocal_migration_758 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrganizerId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_OrganizerId",
                table: "AspNetUsers",
                column: "OrganizerId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organizer_OrganizerId",
                table: "AspNetUsers",
                column: "OrganizerId",
                principalTable: "Organizer",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Organizer_OrganizerId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_OrganizerId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "OrganizerId",
                table: "AspNetUsers");
        }
    }
}
