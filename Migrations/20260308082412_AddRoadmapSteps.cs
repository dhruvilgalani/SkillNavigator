using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillNavigator.Migrations
{
    /// <inheritdoc />
    public partial class AddRoadmapSteps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserProgress");

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "RoadmapSteps",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_RoadmapSteps_CareerPathId",
                table: "RoadmapSteps",
                column: "CareerPathId");

            migrationBuilder.AddForeignKey(
                name: "FK_RoadmapSteps_CareerPaths_CareerPathId",
                table: "RoadmapSteps",
                column: "CareerPathId",
                principalTable: "CareerPaths",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoadmapSteps_CareerPaths_CareerPathId",
                table: "RoadmapSteps");

            migrationBuilder.DropIndex(
                name: "IX_RoadmapSteps_CareerPathId",
                table: "RoadmapSteps");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "RoadmapSteps");

            migrationBuilder.CreateTable(
                name: "UserProgress",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Completed = table.Column<bool>(type: "INTEGER", nullable: false),
                    StepId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProgress", x => x.Id);
                });
        }
    }
}
