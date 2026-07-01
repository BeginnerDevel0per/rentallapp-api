using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RentallApp.Repository.Migrations
{
    /// <inheritdoc />
    public partial class mig11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MainCategories",
                columns: new[] { "Id", "CreateDate", "IsRemove", "Name", "UpdateDate" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Araçlar", null },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Bilgisayar", null },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Ev Eşyası", null },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Spor", null },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Kamera", null },
                    { new Guid("60000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Aletler", null },
                    { new Guid("70000000-0000-0000-0000-000000000007"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Nakliye", null },
                    { new Guid("80000000-0000-0000-0000-000000000008"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Mobilya", null },
                    { new Guid("90000000-0000-0000-0000-000000000009"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Alışveriş", null },
                    { new Guid("a0000000-0000-0000-0000-00000000000a"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Mangal", null },
                    { new Guid("b0000000-0000-0000-0000-00000000000b"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Genel Elektronik", null },
                    { new Guid("c0000000-0000-0000-0000-00000000000c"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Giyim & Moda", null },
                    { new Guid("d0000000-0000-0000-0000-00000000000d"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, "Hobi & Eğlence", null }
                });

            migrationBuilder.InsertData(
                table: "SubCategories",
                columns: new[] { "Id", "CreateDate", "IsRemove", "MainCategoryId", "Name", "UpdateDate" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("10000000-0000-0000-0000-000000000001"), "Otomobil", null },
                    { new Guid("10000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("10000000-0000-0000-0000-000000000001"), "Karavan", null },
                    { new Guid("10000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("10000000-0000-0000-0000-000000000001"), "Motosiklet & ATV", null },
                    { new Guid("10000000-0000-0000-0001-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("10000000-0000-0000-0000-000000000001"), "Bisiklet & Scooter", null },
                    { new Guid("20000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("20000000-0000-0000-0000-000000000002"), "Dizüstü (Laptop)", null },
                    { new Guid("20000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("20000000-0000-0000-0000-000000000002"), "Masaüstü & Monitör", null },
                    { new Guid("20000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("20000000-0000-0000-0000-000000000002"), "Tablet", null },
                    { new Guid("20000000-0000-0000-0001-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("20000000-0000-0000-0000-000000000002"), "Oyuncu Ekipmanları", null },
                    { new Guid("30000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("30000000-0000-0000-0000-000000000003"), "Beyaz Eşya", null },
                    { new Guid("30000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("30000000-0000-0000-0000-000000000003"), "Küçük Ev Aletleri", null },
                    { new Guid("30000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("30000000-0000-0000-0000-000000000003"), "Temizlik Robotları", null },
                    { new Guid("40000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("40000000-0000-0000-0000-000000000004"), "Kamp Çadırı & Ekipmanları", null },
                    { new Guid("40000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("40000000-0000-0000-0000-000000000004"), "Kış Sporları (Kayak, Board)", null },
                    { new Guid("40000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("40000000-0000-0000-0000-000000000004"), "Fitness Aletleri", null },
                    { new Guid("40000000-0000-0000-0001-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("40000000-0000-0000-0000-000000000004"), "Su Sporları (Kano, Sörf)", null },
                    { new Guid("50000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("50000000-0000-0000-0000-000000000005"), "Fotoğraf Makineleri", null },
                    { new Guid("50000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("50000000-0000-0000-0000-000000000005"), "Video & Aksiyon Kameraları", null },
                    { new Guid("50000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("50000000-0000-0000-0000-000000000005"), "Lensler & Aksesuarlar", null },
                    { new Guid("50000000-0000-0000-0001-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("50000000-0000-0000-0000-000000000005"), "Drone", null },
                    { new Guid("60000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("60000000-0000-0000-0000-000000000006"), "Elektrikli El Aletleri", null },
                    { new Guid("60000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("60000000-0000-0000-0000-000000000006"), "Jeneratör & Kompresör", null },
                    { new Guid("60000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("60000000-0000-0000-0000-000000000006"), "Bahçe Makineleri", null },
                    { new Guid("70000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("70000000-0000-0000-0000-000000000007"), "Panelvan & Kamyonet", null },
                    { new Guid("70000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("70000000-0000-0000-0000-000000000007"), "Araç Çekici & Römork", null },
                    { new Guid("70000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("70000000-0000-0000-0000-000000000007"), "Taşıma Arabası & Ekipmanları", null },
                    { new Guid("80000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("80000000-0000-0000-0000-000000000008"), "Ofis & Çalışma Mobilyaları", null },
                    { new Guid("80000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("80000000-0000-0000-0000-000000000008"), "Bahçe & Dış Mekan Mobilyaları", null },
                    { new Guid("80000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("80000000-0000-0000-0000-000000000008"), "Etkinlik & Organizasyon Mobilyaları", null },
                    { new Guid("90000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("90000000-0000-0000-0000-000000000009"), "Pop-up Mağaza & Stant", null },
                    { new Guid("90000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("90000000-0000-0000-0000-000000000009"), "Yazar Kasa & Pos", null },
                    { new Guid("90000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("90000000-0000-0000-0000-000000000009"), "Vitrin & Manken", null },
                    { new Guid("a0000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("a0000000-0000-0000-0000-00000000000a"), "Kömürlü Mangallar", null },
                    { new Guid("a0000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("a0000000-0000-0000-0000-00000000000a"), "Gazlı Barbeküler", null },
                    { new Guid("a0000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("a0000000-0000-0000-0000-00000000000a"), "Elektrikli Izgaralar", null },
                    { new Guid("a0000000-0000-0000-0001-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("a0000000-0000-0000-0000-00000000000a"), "Mangal Ekipmanları & Setleri", null },
                    { new Guid("b0000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("b0000000-0000-0000-0000-00000000000b"), "Telefon & Aksesuar", null },
                    { new Guid("b0000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("b0000000-0000-0000-0000-00000000000b"), "Ses Sistemleri & Amfiler", null },
                    { new Guid("b0000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("b0000000-0000-0000-0000-00000000000b"), "Oyun Konsolları & VR", null },
                    { new Guid("b0000000-0000-0000-0001-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("b0000000-0000-0000-0000-00000000000b"), "Projeksiyon & TV", null },
                    { new Guid("c0000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("c0000000-0000-0000-0000-00000000000c"), "Abiye & Gece Elbisesi", null },
                    { new Guid("c0000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("c0000000-0000-0000-0000-00000000000c"), "Gelinlik & Damatlık", null },
                    { new Guid("c0000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("c0000000-0000-0000-0000-00000000000c"), "Kostüm", null },
                    { new Guid("c0000000-0000-0000-0001-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("c0000000-0000-0000-0000-00000000000c"), "Lüks Çanta", null },
                    { new Guid("d0000000-0000-0000-0001-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("d0000000-0000-0000-0000-00000000000d"), "Müzik Aletleri", null },
                    { new Guid("d0000000-0000-0000-0001-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("d0000000-0000-0000-0000-00000000000d"), "Kutu & Masa Oyunları", null },
                    { new Guid("d0000000-0000-0000-0001-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, new Guid("d0000000-0000-0000-0000-00000000000d"), "Sanat & Çizim Ekipmanları", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000004"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0001-000000000001"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0001-000000000002"));

            migrationBuilder.DeleteData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0001-000000000003"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"));

            migrationBuilder.DeleteData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"));
        }
    }
}
