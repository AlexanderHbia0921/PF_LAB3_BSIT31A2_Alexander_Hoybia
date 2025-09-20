using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PF_LAB3_BSIT31A2_Alexander_Hoybia.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCardModelGreedIsland : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CardNumber",
                table: "Cards",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Effect",
                table: "Cards",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Cards",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UsageLimit",
                table: "Cards",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CardNumber",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "Effect",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "UsageLimit",
                table: "Cards");
        }
    }
}
