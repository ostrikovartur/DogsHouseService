using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DogsHouseService.Migrations
{
    /// <inheritdoc />
    public partial class RenamedTailLengthField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Tail_Length",
                table: "Dogs",
                newName: "TailLength");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TailLength",
                table: "Dogs",
                newName: "Tail_Length");
        }
    }
}
