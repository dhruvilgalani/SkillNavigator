using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillNavigator.Migrations
{
    /// <inheritdoc />
    public partial class AddCareerDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CareerPaths",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "CareerPaths");
        }
    }
}
