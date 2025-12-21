using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASP_NET_EFDEMO_DAY_003.Migrations
{
    /// <inheritdoc />
    public partial class NewCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EFPosts_EFBlogs_BlogID",
                table: "EFPosts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EFPosts",
                table: "EFPosts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EFBlogs",
                table: "EFBlogs");

            migrationBuilder.RenameTable(
                name: "EFPosts",
                newName: "Posts");

            migrationBuilder.RenameTable(
                name: "EFBlogs",
                newName: "Blogs");

            migrationBuilder.RenameIndex(
                name: "IX_EFPosts_BlogID",
                table: "Posts",
                newName: "IX_Posts_BlogID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Posts",
                table: "Posts",
                column: "PostId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Blogs",
                table: "Blogs",
                column: "BlogId");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Blogs_BlogID",
                table: "Posts",
                column: "BlogID",
                principalTable: "Blogs",
                principalColumn: "BlogId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Blogs_BlogID",
                table: "Posts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Posts",
                table: "Posts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Blogs",
                table: "Blogs");

            migrationBuilder.RenameTable(
                name: "Posts",
                newName: "EFPosts");

            migrationBuilder.RenameTable(
                name: "Blogs",
                newName: "EFBlogs");

            migrationBuilder.RenameIndex(
                name: "IX_Posts_BlogID",
                table: "EFPosts",
                newName: "IX_EFPosts_BlogID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EFPosts",
                table: "EFPosts",
                column: "PostId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EFBlogs",
                table: "EFBlogs",
                column: "BlogId");

            migrationBuilder.AddForeignKey(
                name: "FK_EFPosts_EFBlogs_BlogID",
                table: "EFPosts",
                column: "BlogID",
                principalTable: "EFBlogs",
                principalColumn: "BlogId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
