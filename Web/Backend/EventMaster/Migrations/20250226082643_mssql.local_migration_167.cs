using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventMaster.Migrations
{
    /// <inheritdoc />
    public partial class mssqllocal_migration_167 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_TwoFA_TwoFAId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TwoFAId",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TwoFA",
                table: "TwoFA");

            migrationBuilder.RenameTable(
                name: "TwoFA",
                newName: "TwoFAs");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "TwoFAs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TwoFAs",
                table: "TwoFAs",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TwoFAs_UserId",
                table: "TwoFAs",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TwoFAs_AspNetUsers_UserId",
                table: "TwoFAs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TwoFAs_AspNetUsers_UserId",
                table: "TwoFAs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TwoFAs",
                table: "TwoFAs");

            migrationBuilder.DropIndex(
                name: "IX_TwoFAs_UserId",
                table: "TwoFAs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "TwoFAs");

            migrationBuilder.RenameTable(
                name: "TwoFAs",
                newName: "TwoFA");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TwoFA",
                table: "TwoFA",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TwoFAId",
                table: "AspNetUsers",
                column: "TwoFAId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_TwoFA_TwoFAId",
                table: "AspNetUsers",
                column: "TwoFAId",
                principalTable: "TwoFA",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
