using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SyncServer.Migrations
{
    /// <inheritdoc />
    public partial class third_key_field_topic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_topic",
                table: "topic");

            migrationBuilder.AddPrimaryKey(
                name: "PK_topic",
                table: "topic",
                columns: new[] { "DBID", "Modification_Time", "Name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_topic",
                table: "topic");

            migrationBuilder.AddPrimaryKey(
                name: "PK_topic",
                table: "topic",
                columns: new[] { "DBID", "Modification_Time" });
        }
    }
}
