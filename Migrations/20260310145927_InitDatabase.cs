using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillNavigator.Migrations
{
    /// <inheritdoc />
    public partial class InitDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "RoadmapSteps");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "RoadmapSteps",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
