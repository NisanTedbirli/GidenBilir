using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Perspektif.API.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreNationalities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Nationalities",
                columns: new[] { "Id", "Code", "FlagEmoji", "Name" },
                values: new object[,]
                {
                    { 11, "NL", "🇳🇱", "Hollandalı" },
                    { 12, "GR", "🇬🇷", "Yunan" },
                    { 13, "PT", "🇵🇹", "Portekizli" },
                    { 14, "AT", "🇦🇹", "Avusturyalı" },
                    { 15, "CH", "🇨🇭", "İsviçreli" },
                    { 16, "BE", "🇧🇪", "Belçikalı" },
                    { 17, "SE", "🇸🇪", "İsveçli" },
                    { 18, "NO", "🇳🇴", "Norveçli" },
                    { 19, "DK", "🇩🇰", "Danimarkalı" },
                    { 20, "PL", "🇵🇱", "Polonyalı" },
                    { 21, "CZ", "🇨🇿", "Çekli" },
                    { 22, "HU", "🇭🇺", "Macar" },
                    { 23, "HR", "🇭🇷", "Hırvat" },
                    { 24, "RO", "🇷🇴", "Rumen" },
                    { 25, "RS", "🇷🇸", "Sırp" },
                    { 26, "FI", "🇫🇮", "Fin" },
                    { 27, "KR", "🇰🇷", "Güney Koreli" },
                    { 28, "IN", "🇮🇳", "Hintli" },
                    { 29, "TW", "🇹🇼", "Tayvanlı" },
                    { 30, "TH", "🇹🇭", "Taylandlı" },
                    { 31, "ID", "🇮🇩", "Endonezyal" },
                    { 32, "SG", "🇸🇬", "Singapurlu" },
                    { 33, "MY", "🇲🇾", "Malezyalı" },
                    { 34, "VN", "🇻🇳", "Vietnamlı" },
                    { 35, "PH", "🇵🇭", "Filipinli" },
                    { 36, "NP", "🇳🇵", "Nepalli" },
                    { 37, "LK", "🇱🇰", "Sri Lankalı" },
                    { 38, "AE", "🇦🇪", "Emiratli" },
                    { 39, "SA", "🇸🇦", "Suudi" },
                    { 40, "QA", "🇶🇦", "Katarlı" },
                    { 41, "IL", "🇮🇱", "İsrailli" },
                    { 42, "EG", "🇪🇬", "Mısırlı" },
                    { 43, "MA", "🇲🇦", "Faslı" },
                    { 44, "ZA", "🇿🇦", "Güney Afrikalı" },
                    { 45, "KE", "🇰🇪", "Kenyalı" },
                    { 46, "TN", "🇹🇳", "Tunuslu" },
                    { 47, "CA", "🇨🇦", "Kanadalı" },
                    { 48, "MX", "🇲🇽", "Meksikalı" },
                    { 49, "BR", "🇧🇷", "Brezilyalı" },
                    { 50, "AR", "🇦🇷", "Arjantinli" },
                    { 51, "CO", "🇨🇴", "Kolombiyalı" },
                    { 52, "PE", "🇵🇪", "Perulu" },
                    { 53, "CU", "🇨🇺", "Kübalı" },
                    { 54, "AU", "🇦🇺", "Avustralyalı" },
                    { 55, "NZ", "🇳🇿", "Yeni Zelandalı" },
                    { 56, "GE", "🇬🇪", "Gürcü" },
                    { 57, "AZ", "🇦🇿", "Azerbaycanlı" },
                    { 58, "AL", "🇦🇱", "Arnavut" },
                    { 59, "ME", "🇲🇪", "Karadağlı" },
                    { 60, "HK", "🇭🇰", "Hong Konglu" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Nationalities",
                keyColumn: "Id",
                keyValue: 60);
        }
    }
}
