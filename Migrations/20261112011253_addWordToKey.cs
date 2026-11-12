using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SyncServer.Migrations
{
    /// <inheritdoc />
    public partial class addWordToKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_dict",
                table: "dict");

            migrationBuilder.RenameColumn(
                name: "Word",
                table: "dict",
                newName: "Name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_dict",
                table: "dict",
                columns: new[] { "DBID", "Modification_Time", "Name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_dict",
                table: "dict");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "dict",
                newName: "Word");

            migrationBuilder.AddPrimaryKey(
                name: "PK_dict",
                table: "dict",
                columns: new[] { "DBID", "Modification_Time" });
        }
    }
}
