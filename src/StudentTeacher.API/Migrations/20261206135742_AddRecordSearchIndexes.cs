using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentTeacher.API.Migrations
{
    /// <inheritdoc />
    public partial class AddRecordSearchIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AcademicRecords_Subject",
                table: "AcademicRecords",
                column: "Subject");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicRecords_Title",
                table: "AcademicRecords",
                column: "Title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AcademicRecords_Subject",
                table: "AcademicRecords");

            migrationBuilder.DropIndex(
                name: "IX_AcademicRecords_Title",
                table: "AcademicRecords");
        }
    }
}
