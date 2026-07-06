using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeagueManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_OnDlete_ForTransferConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Clubs_FromClubId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Clubs_ToClubId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Players_PlayerId",
                table: "Transfers");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Clubs_FromClubId",
                table: "Transfers",
                column: "FromClubId",
                principalTable: "Clubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Clubs_ToClubId",
                table: "Transfers",
                column: "ToClubId",
                principalTable: "Clubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Players_PlayerId",
                table: "Transfers",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Clubs_FromClubId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Clubs_ToClubId",
                table: "Transfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Transfers_Players_PlayerId",
                table: "Transfers");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Clubs_FromClubId",
                table: "Transfers",
                column: "FromClubId",
                principalTable: "Clubs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Clubs_ToClubId",
                table: "Transfers",
                column: "ToClubId",
                principalTable: "Clubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transfers_Players_PlayerId",
                table: "Transfers",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
