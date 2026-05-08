using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Perspektif.API.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreCountriesAndDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "IT", "🇮🇹", "İtalya" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "ES", "🇪🇸", "İspanya" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "NL", "🇳🇱", "Hollanda" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "GR", "🇬🇷", "Yunanistan" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "PT", "🇵🇹", "Portekiz" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "AT", "🇦🇹", "Avusturya" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "CH", "🇨🇭", "İsviçre" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "BE", "🇧🇪", "Belçika" });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Code", "FlagEmoji", "Name" },
                values: new object[,]
                {
                    { 13, "SE", "🇸🇪", "İsveç" },
                    { 14, "NO", "🇳🇴", "Norveç" },
                    { 15, "DK", "🇩🇰", "Danimarka" },
                    { 16, "PL", "🇵🇱", "Polonya" },
                    { 17, "CZ", "🇨🇿", "Çekya" },
                    { 18, "HU", "🇭🇺", "Macaristan" },
                    { 19, "HR", "🇭🇷", "Hırvatistan" },
                    { 20, "RS", "🇷🇸", "Sırbistan" },
                    { 21, "RO", "🇷🇴", "Romanya" },
                    { 22, "RU", "🇷🇺", "Rusya" },
                    { 23, "FI", "🇫🇮", "Finlandiya" },
                    { 24, "JP", "🇯🇵", "Japonya" },
                    { 25, "KR", "🇰🇷", "Güney Kore" },
                    { 26, "CN", "🇨🇳", "Çin" },
                    { 27, "IN", "🇮🇳", "Hindistan" },
                    { 28, "TH", "🇹🇭", "Tayland" },
                    { 29, "ID", "🇮🇩", "Endonezya" },
                    { 30, "SG", "🇸🇬", "Singapur" },
                    { 31, "MY", "🇲🇾", "Malezya" },
                    { 32, "VN", "🇻🇳", "Vietnam" },
                    { 33, "PH", "🇵🇭", "Filipinler" },
                    { 34, "TW", "🇹🇼", "Tayvan" },
                    { 35, "HK", "🇭🇰", "Hong Kong" },
                    { 36, "NP", "🇳🇵", "Nepal" },
                    { 37, "LK", "🇱🇰", "Sri Lanka" },
                    { 38, "AE", "🇦🇪", "Dubai (BAE)" },
                    { 39, "SA", "🇸🇦", "Suudi Arabistan" },
                    { 40, "QA", "🇶🇦", "Katar" },
                    { 41, "IL", "🇮🇱", "İsrail" },
                    { 42, "EG", "🇪🇬", "Mısır" },
                    { 43, "MA", "🇲🇦", "Fas" },
                    { 44, "ZA", "🇿🇦", "Güney Afrika" },
                    { 45, "KE", "🇰🇪", "Kenya" },
                    { 46, "TN", "🇹🇳", "Tunus" },
                    { 47, "US", "🇺🇸", "ABD" },
                    { 48, "CA", "🇨🇦", "Kanada" },
                    { 49, "MX", "🇲🇽", "Meksika" },
                    { 50, "BR", "🇧🇷", "Brezilya" },
                    { 51, "AR", "🇦🇷", "Arjantin" },
                    { 52, "CO", "🇨🇴", "Kolombiya" },
                    { 53, "PE", "🇵🇪", "Peru" },
                    { 54, "CU", "🇨🇺", "Küba" },
                    { 55, "AU", "🇦🇺", "Avustralya" },
                    { 56, "NZ", "🇳🇿", "Yeni Zelanda" },
                    { 57, "GE", "🇬🇪", "Gürcistan" },
                    { 58, "AZ", "🇦🇿", "Azerbaycan" },
                    { 59, "AL", "🇦🇱", "Arnavutluk" },
                    { 60, "ME", "🇲🇪", "Karadağ" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "US", "🇺🇸", "ABD" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "JP", "🇯🇵", "Japonya" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "IT", "🇮🇹", "İtalya" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "ES", "🇪🇸", "İspanya" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "NL", "🇳🇱", "Hollanda" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "GR", "🇬🇷", "Yunanistan" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "TH", "🇹🇭", "Tayland" });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "FlagEmoji", "Name" },
                values: new object[] { "AE", "🇦🇪", "Dubai (BAE)" });
        }
    }
}
