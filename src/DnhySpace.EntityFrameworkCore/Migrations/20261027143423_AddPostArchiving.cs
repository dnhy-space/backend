using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DnhySpace.Migrations
{
    /// <inheritdoc />
    public partial class AddPostArchiving : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AppPosts_Visibility_OccurredAt",
                table: "AppPosts");

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "AppPosts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_AppPosts_IsArchived_Visibility_OccurredAt",
                table: "AppPosts",
                columns: new[] { "IsArchived", "Visibility", "OccurredAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AppPosts_IsArchived_Visibility_OccurredAt",
                table: "AppPosts");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "AppPosts");

            migrationBuilder.CreateIndex(
                name: "IX_AppPosts_Visibility_OccurredAt",
                table: "AppPosts",
                columns: new[] { "Visibility", "OccurredAt" });
        }
    }
}
