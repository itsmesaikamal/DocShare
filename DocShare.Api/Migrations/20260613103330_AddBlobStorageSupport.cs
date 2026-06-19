using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocShare.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBlobStorageSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StoredFileName",
                table: "Documents",
                newName: "BlobName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BlobName",
                table: "Documents",
                newName: "StoredFileName");
        }
    }
}
