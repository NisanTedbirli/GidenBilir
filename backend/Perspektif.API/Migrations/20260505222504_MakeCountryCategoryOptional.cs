using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Perspektif.API.Migrations
{
    /// <inheritdoc />
    public partial class MakeCountryCategoryOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Experiences_Categories_CategoryId",
                table: "Experiences");

            migrationBuilder.DropForeignKey(
                name: "FK_Experiences_Countries_CountryId",
                table: "Experiences");

            migrationBuilder.AlterColumn<int>(
                name: "CountryId",
                table: "Experiences",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Experiences",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Experiences_Categories_CategoryId",
                table: "Experiences",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Experiences_Countries_CountryId",
                table: "Experiences",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Experiences_Categories_CategoryId",
                table: "Experiences");

            migrationBuilder.DropForeignKey(
                name: "FK_Experiences_Countries_CountryId",
                table: "Experiences");

            migrationBuilder.AlterColumn<int>(
                name: "CountryId",
                table: "Experiences",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Experiences",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Experiences_Categories_CategoryId",
                table: "Experiences",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Experiences_Countries_CountryId",
                table: "Experiences",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
