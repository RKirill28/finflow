using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinFlow.Migrations
{
    /// <inheritdoc />
    public partial class AddedTextHexColorToCardTyeps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TextHexColor",
                table: "CardTypes",
                type: "character varying(7)",
                nullable: false,
                defaultValue: "#000000");

            migrationBuilder.AddCheckConstraint(
                name: "CK_TextColorHexConstraint",
                table: "CardTypes",
                sql: "\"TextHexColor\" ~* '^#[a-f0-9]{6}$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_TextColorHexConstraint",
                table: "CardTypes");

            migrationBuilder.DropColumn(
                name: "TextHexColor",
                table: "CardTypes");
        }
    }
}
