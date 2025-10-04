using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mentori.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMentorIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MentorSkills_MentorsId_SkillsId",
                table: "MentorSkills");

            migrationBuilder.CreateIndex(
                name: "IX_Mentors_HourlyRate",
                table: "Mentors",
                column: "HourlyRate");

            migrationBuilder.CreateIndex(
                name: "IX_Mentors_Rating",
                table: "Mentors",
                column: "Rating");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Mentors_HourlyRate",
                table: "Mentors");

            migrationBuilder.DropIndex(
                name: "IX_Mentors_Rating",
                table: "Mentors");

            migrationBuilder.CreateIndex(
                name: "IX_MentorSkills_MentorsId_SkillsId",
                table: "MentorSkills",
                columns: new[] { "MentorsId", "SkillsId" });
        }
    }
}
