using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DnhySpace.Migrations
{
    /// <inheritdoc />
    public partial class AddPostCollections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CollectionId",
                table: "AppPosts",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppPostCollections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Icon = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPostCollections", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppPosts_CollectionId",
                table: "AppPosts",
                column: "CollectionId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPostCollections_Kind_SortOrder",
                table: "AppPostCollections",
                columns: new[] { "Kind", "SortOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppPostCollections");

            migrationBuilder.DropIndex(
                name: "IX_AppPosts_CollectionId",
                table: "AppPosts");

            migrationBuilder.DropColumn(
                name: "CollectionId",
                table: "AppPosts");
        }
    }
}
