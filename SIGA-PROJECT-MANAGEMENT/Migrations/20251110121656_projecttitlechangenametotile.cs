using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGA_PROJECT_MANAGEMENT.Migrations
{
    /// <inheritdoc />
    public partial class projecttitlechangenametotile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TeamName",
                table: "Projects",
                newName: "ProjectTitle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProjectTitle",
                table: "Projects",
                newName: "TeamName");
        }
    }
}
