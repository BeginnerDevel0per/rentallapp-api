using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentallApp.Repository.Migrations
{
    /// <inheritdoc />
    public partial class mig12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "SubCategories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "MainCategories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                column: "Slug",
                value: "araclar");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "Slug",
                value: "bilgisayar");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "Slug",
                value: "ev-esyasi");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"),
                column: "Slug",
                value: "spor");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                column: "Slug",
                value: "kamera");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000006"),
                column: "Slug",
                value: "aletler");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000007"),
                column: "Slug",
                value: "nakliye");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000008"),
                column: "Slug",
                value: "mobilya");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000009"),
                column: "Slug",
                value: "alisveris");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0000-00000000000a"),
                column: "Slug",
                value: "mangal");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0000-00000000000b"),
                column: "Slug",
                value: "genel-elektronik");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0000-00000000000c"),
                column: "Slug",
                value: "giyim-moda");

            migrationBuilder.UpdateData(
                table: "MainCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0000-00000000000d"),
                column: "Slug",
                value: "hobi-eglence");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "otomobil");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "karavan");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "motosiklet-atv");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0001-000000000004"),
                column: "Slug",
                value: "bisiklet-scooter");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "dizustu-laptop");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "masaustu-monitor");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "tablet");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0001-000000000004"),
                column: "Slug",
                value: "oyuncu-ekipmanlari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "beyaz-esya");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "kucuk-ev-aletleri");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "temizlik-robotlari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "kamp-cadiri-ekipmanlari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "kis-sporlari-kayak-board");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "fitness-aletleri");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0001-000000000004"),
                column: "Slug",
                value: "su-sporlari-kano-sorf");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "fotograf-makineleri");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "video-aksiyon-kameralari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "lensler-aksesuarlar");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0001-000000000004"),
                column: "Slug",
                value: "drone");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "elektrikli-el-aletleri");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "jenerator-kompresor");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "bahce-makineleri");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "panelvan-kamyonet");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "arac-cekici-romork");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "tasima-arabasi-ekipmanlari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "ofis-calisma-mobilyalari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "bahce-dis-mekan-mobilyalari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "etkinlik-organizasyon-mobilyalari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "pop-up-magaza-stant");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "yazar-kasa-pos");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "vitrin-manken");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "komurlu-mangallar");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "gazli-barbekuler");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "elektrikli-izgaralar");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("a0000000-0000-0000-0001-000000000004"),
                column: "Slug",
                value: "mangal-ekipmanlari-setleri");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "telefon-aksesuar");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "ses-sistemleri-amfiler");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "oyun-konsollari-vr");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("b0000000-0000-0000-0001-000000000004"),
                column: "Slug",
                value: "projeksiyon-tv");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "abiye-gece-elbisesi");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "gelinlik-damatlik");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "kostum");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("c0000000-0000-0000-0001-000000000004"),
                column: "Slug",
                value: "luks-canta");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0001-000000000001"),
                column: "Slug",
                value: "muzik-aletleri");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0001-000000000002"),
                column: "Slug",
                value: "kutu-masa-oyunlari");

            migrationBuilder.UpdateData(
                table: "SubCategories",
                keyColumn: "Id",
                keyValue: new Guid("d0000000-0000-0000-0001-000000000003"),
                column: "Slug",
                value: "sanat-cizim-ekipmanlari");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "SubCategories");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "MainCategories");
        }
    }
}
