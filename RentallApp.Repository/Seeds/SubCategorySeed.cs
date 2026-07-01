using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentallApp.Entity.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Repository.Seeds
{
    public class SubCategorySeed : IEntityTypeConfiguration<SubCategory>
    {
        public void Configure(EntityTypeBuilder<SubCategory> builder)
        {
            var createDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Ana Kategori Guid'leri (MainCategorySeed ile aynı olmalı)
            var idAraçlar = Guid.Parse("10000000-0000-0000-0000-000000000001");
            var idBilgisayar = Guid.Parse("20000000-0000-0000-0000-000000000002");
            var idEvEsyasi = Guid.Parse("30000000-0000-0000-0000-000000000003");
            var idSpor = Guid.Parse("40000000-0000-0000-0000-000000000004");
            var idKamera = Guid.Parse("50000000-0000-0000-0000-000000000005");
            var idAletler = Guid.Parse("60000000-0000-0000-0000-000000000006");
            var idNakliye = Guid.Parse("70000000-0000-0000-0000-000000000007");
            var idMobilya = Guid.Parse("80000000-0000-0000-0000-000000000008");
            var idAlisveris = Guid.Parse("90000000-0000-0000-0000-000000000009");
            var idMangal = Guid.Parse("a0000000-0000-0000-0000-00000000000a");
            var idElektronik = Guid.Parse("b0000000-0000-0000-0000-00000000000b");
            var idModa = Guid.Parse("c0000000-0000-0000-0000-00000000000c");
            var idHobi = Guid.Parse("d0000000-0000-0000-0000-00000000000d");

            builder.HasData(
                // 1. ARAÇLAR
                new SubCategory { Id = Guid.Parse("10000000-0000-0000-0001-000000000001"), MainCategoryId = idAraçlar, Name = "Otomobil", Slug = "otomobil", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("10000000-0000-0000-0001-000000000002"), MainCategoryId = idAraçlar, Name = "Karavan", Slug = "karavan", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("10000000-0000-0000-0001-000000000003"), MainCategoryId = idAraçlar, Name = "Motosiklet & ATV", Slug = "motosiklet-atv", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("10000000-0000-0000-0001-000000000004"), MainCategoryId = idAraçlar, Name = "Bisiklet & Scooter", Slug = "bisiklet-scooter", CreateDate = createDate },

                // 2. BİLGİSAYAR
                new SubCategory { Id = Guid.Parse("20000000-0000-0000-0001-000000000001"), MainCategoryId = idBilgisayar, Name = "Dizüstü (Laptop)", Slug = "dizustu-laptop", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("20000000-0000-0000-0001-000000000002"), MainCategoryId = idBilgisayar, Name = "Masaüstü & Monitör", Slug = "masaustu-monitor", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("20000000-0000-0000-0001-000000000003"), MainCategoryId = idBilgisayar, Name = "Tablet", Slug = "tablet", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("20000000-0000-0000-0001-000000000004"), MainCategoryId = idBilgisayar, Name = "Oyuncu Ekipmanları", Slug = "oyuncu-ekipmanlari", CreateDate = createDate },

                // 3. EV EŞYASI
                new SubCategory { Id = Guid.Parse("30000000-0000-0000-0001-000000000001"), MainCategoryId = idEvEsyasi, Name = "Beyaz Eşya", Slug = "beyaz-esya", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("30000000-0000-0000-0001-000000000002"), MainCategoryId = idEvEsyasi, Name = "Küçük Ev Aletleri", Slug = "kucuk-ev-aletleri", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("30000000-0000-0000-0001-000000000003"), MainCategoryId = idEvEsyasi, Name = "Temizlik Robotları", Slug = "temizlik-robotlari", CreateDate = createDate },

                // 4. SPOR
                new SubCategory { Id = Guid.Parse("40000000-0000-0000-0001-000000000001"), MainCategoryId = idSpor, Name = "Kamp Çadırı & Ekipmanları", Slug = "kamp-cadiri-ekipmanlari", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("40000000-0000-0000-0001-000000000002"), MainCategoryId = idSpor, Name = "Kış Sporları (Kayak, Board)", Slug = "kis-sporlari-kayak-board", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("40000000-0000-0000-0001-000000000003"), MainCategoryId = idSpor, Name = "Fitness Aletleri", Slug = "fitness-aletleri", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("40000000-0000-0000-0001-000000000004"), MainCategoryId = idSpor, Name = "Su Sporları (Kano, Sörf)", Slug = "su-sporlari-kano-sorf", CreateDate = createDate },

                // 5. KAMERA
                new SubCategory { Id = Guid.Parse("50000000-0000-0000-0001-000000000001"), MainCategoryId = idKamera, Name = "Fotoğraf Makineleri", Slug = "fotograf-makineleri", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("50000000-0000-0000-0001-000000000002"), MainCategoryId = idKamera, Name = "Video & Aksiyon Kameraları", Slug = "video-aksiyon-kameralari", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("50000000-0000-0000-0001-000000000003"), MainCategoryId = idKamera, Name = "Lensler & Aksesuarlar", Slug = "lensler-aksesuarlar", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("50000000-0000-0000-0001-000000000004"), MainCategoryId = idKamera, Name = "Drone", Slug = "drone", CreateDate = createDate },

                // 6. ALETLER (Yapı/Hırdavat)
                new SubCategory { Id = Guid.Parse("60000000-0000-0000-0001-000000000001"), MainCategoryId = idAletler, Name = "Elektrikli El Aletleri", Slug = "elektrikli-el-aletleri", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("60000000-0000-0000-0001-000000000002"), MainCategoryId = idAletler, Name = "Jeneratör & Kompresör", Slug = "jenerator-kompresor", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("60000000-0000-0000-0001-000000000003"), MainCategoryId = idAletler, Name = "Bahçe Makineleri", Slug = "bahce-makineleri", CreateDate = createDate },

                // 7. NAKLİYE
                new SubCategory { Id = Guid.Parse("70000000-0000-0000-0001-000000000001"), MainCategoryId = idNakliye, Name = "Panelvan & Kamyonet", Slug = "panelvan-kamyonet", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("70000000-0000-0000-0001-000000000002"), MainCategoryId = idNakliye, Name = "Araç Çekici & Römork", Slug = "arac-cekici-romork", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("70000000-0000-0000-0001-000000000003"), MainCategoryId = idNakliye, Name = "Taşıma Arabası & Ekipmanları", Slug = "tasima-arabasi-ekipmanlari", CreateDate = createDate },

                // 8. MOBİLYA
                new SubCategory { Id = Guid.Parse("80000000-0000-0000-0001-000000000001"), MainCategoryId = idMobilya, Name = "Ofis & Çalışma Mobilyaları", Slug = "ofis-calisma-mobilyalari", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("80000000-0000-0000-0001-000000000002"), MainCategoryId = idMobilya, Name = "Bahçe & Dış Mekan Mobilyaları", Slug = "bahce-dis-mekan-mobilyalari", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("80000000-0000-0000-0001-000000000003"), MainCategoryId = idMobilya, Name = "Etkinlik & Organizasyon Mobilyaları", Slug = "etkinlik-organizasyon-mobilyalari", CreateDate = createDate },

                // 9. ALIŞVERİŞ (Ticari/Stant kiralama)
                new SubCategory { Id = Guid.Parse("90000000-0000-0000-0001-000000000001"), MainCategoryId = idAlisveris, Name = "Pop-up Mağaza & Stant", Slug = "pop-up-magaza-stant", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("90000000-0000-0000-0001-000000000002"), MainCategoryId = idAlisveris, Name = "Yazar Kasa & Pos", Slug = "yazar-kasa-pos", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("90000000-0000-0000-0001-000000000003"), MainCategoryId = idAlisveris, Name = "Vitrin & Manken", Slug = "vitrin-manken", CreateDate = createDate },

                // 10. MANGAL (Özel İstek)
                new SubCategory { Id = Guid.Parse("a0000000-0000-0000-0001-000000000001"), MainCategoryId = idMangal, Name = "Kömürlü Mangallar", Slug = "komurlu-mangallar", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("a0000000-0000-0000-0001-000000000002"), MainCategoryId = idMangal, Name = "Gazlı Barbeküler", Slug = "gazli-barbekuler", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("a0000000-0000-0000-0001-000000000003"), MainCategoryId = idMangal, Name = "Elektrikli Izgaralar", Slug = "elektrikli-izgaralar", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("a0000000-0000-0000-0001-000000000004"), MainCategoryId = idMangal, Name = "Mangal Ekipmanları & Setleri", Slug = "mangal-ekipmanlari-setleri", CreateDate = createDate },

                // 11. GENEL ELEKTRONİK
                new SubCategory { Id = Guid.Parse("b0000000-0000-0000-0001-000000000001"), MainCategoryId = idElektronik, Name = "Telefon & Aksesuar", Slug = "telefon-aksesuar", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("b0000000-0000-0000-0001-000000000002"), MainCategoryId = idElektronik, Name = "Ses Sistemleri & Amfiler", Slug = "ses-sistemleri-amfiler", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("b0000000-0000-0000-0001-000000000003"), MainCategoryId = idElektronik, Name = "Oyun Konsolları & VR", Slug = "oyun-konsollari-vr", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("b0000000-0000-0000-0001-000000000004"), MainCategoryId = idElektronik, Name = "Projeksiyon & TV", Slug = "projeksiyon-tv", CreateDate = createDate },

                // 12. GİYİM & MODA
                new SubCategory { Id = Guid.Parse("c0000000-0000-0000-0001-000000000001"), MainCategoryId = idModa, Name = "Abiye & Gece Elbisesi", Slug = "abiye-gece-elbisesi", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("c0000000-0000-0000-0001-000000000002"), MainCategoryId = idModa, Name = "Gelinlik & Damatlık", Slug = "gelinlik-damatlik", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("c0000000-0000-0000-0001-000000000003"), MainCategoryId = idModa, Name = "Kostüm", Slug = "kostum", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("c0000000-0000-0000-0001-000000000004"), MainCategoryId = idModa, Name = "Lüks Çanta", Slug = "luks-canta", CreateDate = createDate },

                // 13. HOBİ & EĞLENCE
                new SubCategory { Id = Guid.Parse("d0000000-0000-0000-0001-000000000001"), MainCategoryId = idHobi, Name = "Müzik Aletleri", Slug = "muzik-aletleri", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("d0000000-0000-0000-0001-000000000002"), MainCategoryId = idHobi, Name = "Kutu & Masa Oyunları", Slug = "kutu-masa-oyunlari", CreateDate = createDate },
                new SubCategory { Id = Guid.Parse("d0000000-0000-0000-0001-000000000003"), MainCategoryId = idHobi, Name = "Sanat & Çizim Ekipmanları", Slug = "sanat-cizim-ekipmanlari", CreateDate = createDate }
            );
        }
    }
}
