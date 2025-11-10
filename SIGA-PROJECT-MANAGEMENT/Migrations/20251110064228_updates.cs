using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGA_PROJECT_MANAGEMENT.Migrations
{
    /// <inheritdoc />
    public partial class updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_AspNetUsers_ProjectOwnerId",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_ProjectOwnerId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "ProjectOwnerId",
                table: "Organizations");

            migrationBuilder.AlterColumn<string>(
                name: "OwnerID",
                table: "Organizations",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_OwnerID",
                table: "Organizations",
                column: "OwnerID");

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_AspNetUsers_OwnerID",
                table: "Organizations",
                column: "OwnerID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organizations_AspNetUsers_OwnerID",
                table: "Organizations");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_OwnerID",
                table: "Organizations");

            migrationBuilder.AlterColumn<string>(
                name: "OwnerID",
                table: "Organizations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "ProjectOwnerId",
                table: "Organizations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ProjectOwnerId",
                table: "Organizations",
                column: "ProjectOwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Organizations_AspNetUsers_ProjectOwnerId",
                table: "Organizations",
                column: "ProjectOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
