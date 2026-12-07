using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinFlow.Migrations
{
    /// <inheritdoc />
    public partial class AddedGradientColorsToCardType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StartHexColor",
                table: "CardTypes",
                type: "character varying(7)",
                nullable: false,
                defaultValue: "#B5D2BC");
            
            migrationBuilder.AddColumn<string>(
                name: "StopHexColor",
                table: "CardTypes",
                type: "character varying(7)",
                nullable: false,
                defaultValue: "#B5D2BC");
            
            migrationBuilder.AddColumn<string>(
                name: "BorderHexColor",
                table: "CardTypes",
                type: "character varying(7)",
                nullable: false,
                defaultValue: "#B5D2BC");
            
            migrationBuilder.AddCheckConstraint(
                name: "CK_StartHexColorConstraint",
                table: "CardTypes",
                sql: "\"StartHexColor\" ~* '^#[a-f0-9]{6}$'");
            
            migrationBuilder.AddCheckConstraint(
                name: "CK_StopHexColorConstraint",
                table: "CardTypes",
                sql: "\"StopHexColor\" ~* '^#[a-f0-9]{6}$'");
            
            migrationBuilder.AddCheckConstraint(
                name: "CK_BorderHexColorConstraint",
                table: "CardTypes",
                sql: "\"BorderHexColor\" ~* '^#[a-f0-9]{6}$'");
            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
