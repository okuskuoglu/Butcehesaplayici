using System;
using System.Collections.Generic;
using System.Globalization;

namespace KisiselButcePlanlayici
{
    // Gelir ve gider kayıtlarını tutan basit model
    class Islem
    {
        public string Tur { get; set; }        // "Gelir" veya "Gider"
        public string Kategori { get; set; }
        public string Aciklama { get; set; }
        public decimal Tutar { get; set; }
        public int Ay { get; set; }            // 1 - 12 arası
    }

    class Program
    {
        static List<Islem> islemler = new List<Islem>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            OrnekVerileriYukle();

            bool devam = true;
            while (devam)
            {
                Console.WriteLine("\n KİŞİSEL BÜTÇE VE HEDEF TASARRUF PLANLAYICI ");
                Console.WriteLine("1. Yeni Gelir / Gider Ekle");
                Console.WriteLine("2. Aylık Harcama Filtrele ve Ara");
                Console.WriteLine("3. Genel Özet ve Net Bakiye");
                Console.WriteLine("4. Hedef Tasarruf Süresi Simülasyonu");
                Console.WriteLine("5. Gelir / Gider Sil");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        IslemEkle();
                        break;
                    case "2":
                        HarcamaFiltrele();
                        break;
                    case "3":
                        OzetGoster();
                        break;
                    case "4":
                        TasarrufSimulasyonuBaslat();
                        break;
                    case "5":
                        IslemSil();
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 0-4 arasında bir değer girin.");
                        break;
                }
            }
        }

        // 1. switch-case ile gelir/gider kategorisi seçimi ve kayıt ekleme
        static void IslemEkle()
        {
            Console.WriteLine("\nİşlem Türü: (1) Gelir, (2) Gider");
            Console.Write("Seçim: ");
            string turSecim = Console.ReadLine();

            string tur;
            string kategori = "Diğer";

            switch (turSecim)
            {
                case "1":
                    tur = "Gelir";
                    Console.WriteLine("Gelir Kategorisi: (1) Maaş, (2) Ek İş / Freelance, (3) Yatırım, (4) Diğer");
                    Console.Write("Kategori: ");
                    switch (Console.ReadLine())
                    {
                        case "1": kategori = "Maaş"; break;
                        case "2": kategori = "Ek İş"; break;
                        case "3": kategori = "Yatırım"; break;
                        default: kategori = "Diğer Gelir"; break;
                    }
                    break;

                case "2":
                    tur = "Gider";
                    Console.WriteLine("Gider Kategorisi: (1) Kira/Konut, (2) Market/Gıda, (3) Faturalar, (4) Ulaşım, (5) Eğlence, (6) Diğer");
                    Console.Write("Kategori: ");
                    switch (Console.ReadLine())
                    {
                        case "1": kategori = "Kira/Konut"; break;
                        case "2": kategori = "Market/Gıda"; break;
                        case "3": kategori = "Faturalar"; break;
                        case "4": kategori = "Ulaşım"; break;
                        case "5": kategori = "Eğlence"; break;
                        default: kategori = "Diğer Gider"; break;
                    }
                    break;

                default:
                    Console.WriteLine("Geçersiz işlem türü.");
                    return;
            }

            Console.Write("Açıklama: ");
            string aciklama = Console.ReadLine();

            Console.Write("Tutar (TL): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal tutar) || tutar <= 0)
            {
                Console.WriteLine("Geçersiz tutar!");
                return;
            }

            Console.Write("Ay (1-12): ");
            if (!int.TryParse(Console.ReadLine(), out int ay) || ay < 1 || ay > 12)
            {
                Console.WriteLine("Geçersiz ay! 1-12 arasında bir sayı girmelisiniz.");
                return;
            }

            islemler.Add(new Islem
            {
                Tur = tur,
                Kategori = kategori,
                Aciklama = aciklama,
                Tutar = tutar,
                Ay = ay
            });

            Console.WriteLine($"\n[Başarılı] {ay}. aya '{kategori}' kategorisinde {tutar:C2} tutarında {tur.ToLower()} eklendi.");
        }

        // 2. Döngüler ve string arama ile aylık harcama filtreleme
        static void HarcamaFiltrele()
        {
            Console.Write("\nFiltrelemek istediğiniz ay (Tümü için 0 girin): ");
            int.TryParse(Console.ReadLine(), out int hedefAy);

            Console.Write("Açıklama veya kategoride aranacak kelime (Boş bırakabilirsiniz): ");
            string aramaMetni = (Console.ReadLine() ?? "").Trim().ToLower();

            Console.WriteLine("\n--- FİLTRELENEN HARCAMALAR ---");
            decimal toplamFiltrelenen = 0;
            int bulunanSayisi = 0;

            for (int i = 0; i < islemler.Count; i++)
            {
                Islem islem = islemler[i];

                // Sadece giderleri listele
                if (islem.Tur != "Gider") continue;

                // Ay kontrolü
                bool ayEslesiyor = (hedefAy == 0) || (islem.Ay == hedefAy);

                // String arama (büyük/küçük harf duyarsız)
                bool metinEslesiyor = string.IsNullOrEmpty(aramaMetni) ||
                                      islem.Aciklama.ToLower().Contains(aramaMetni) ||
                                      islem.Kategori.ToLower().Contains(aramaMetni);

                if (ayEslesiyor && metinEslesiyor)
                {
                    Console.WriteLine($"[{islem.Ay}. Ay] {islem.Kategori,-12} | {islem.Aciklama,-22} | {islem.Tutar,10:C2}");
                    toplamFiltrelenen += islem.Tutar;
                    bulunanSayisi++;
                }
            }

            if (bulunanSayisi == 0)
            {
                Console.WriteLine("Kriterlere uygun harcama bulunamadı.");
            }
            else
            {
                Console.WriteLine(new string('-', 55));
                Console.WriteLine($"Toplam {bulunanSayisi} kayıt bulundu. Toplam Harcama: {toplamFiltrelenen:C2}");
            }
        }

        // 3. Genel gelir-gider özeti
        static void OzetGoster()
        {
            decimal toplamGelir = 0;
            decimal toplamGider = 0;

            foreach (var islem in islemler)
            {
                if (islem.Tur == "Gelir")
                    toplamGelir += islem.Tutar;
                else
                    toplamGider += islem.Tutar;
            }

            decimal netBakiye = toplamGelir - toplamGider;

            Console.WriteLine("\n--- GENEL BÜTÇE ÖZETİ ---");
            Console.WriteLine($"Toplam Gelir : {toplamGelir:C2}");
            Console.WriteLine($"Toplam Gider : {toplamGider:C2}");
            Console.WriteLine($"Net Bakiye   : {netBakiye:C2}");
        }

        // 4. Özyinelemeli (Recursive) Bileşik Tasarruf / Hedef Süre Simülasyonu
        static void TasarrufSimulasyonuBaslat()
        {
            Console.WriteLine("\n--- HEDEF TASARRUF SİMÜLASYONU ---");
            Console.Write("Başlangıç Birikimi (TL): ");
            decimal.TryParse(Console.ReadLine(), out decimal baslangic);

            Console.Write("Aylık Düzenli Tasarruf (TL): ");
            decimal.TryParse(Console.ReadLine(), out decimal aylikKatki);

            Console.Write("Beklenen Aylık Getiri Oranı (% - örn: 2,5): ");
            double.TryParse(Console.ReadLine(), out double aylikOranYuzde);

            Console.Write("Hedeflenen Tutar (TL): ");
            decimal.TryParse(Console.ReadLine(), out decimal hedef);

            if (hedef <= baslangic)
            {
                Console.WriteLine("Hedef tutara zaten ulaşmışsınız! (0 Ay)");
                return;
            }

            if (aylikKatki <= 0 && aylikOranYuzde <= 0)
            {
                Console.WriteLine("Aylık katkı ve getiri oranı 0 iken hedefe ulaşılamaz.");
                return;
            }

            Console.WriteLine("\nAy | Başlangıç | Getiri | Katkı | Ay Sonu Bakiye");
            Console.WriteLine(new string('-', 60));

            int gerekenAy = HedefSuresiHesapla(baslangic, aylikKatki, aylikOranYuzde / 100.0, hedef, 0);

            if (gerekenAy >= 600)
            {
                Console.WriteLine("\nUyarı: Mevcut değerlerle hedefe 50 yıl (600 ay) içinde ulaşılamıyor.");
            }
            else
            {
                int yil = gerekenAy / 12;
                int kalanAy = gerekenAy % 12;
                Console.WriteLine($"\nHedefe ({hedef:C2}) ulaşmak için gereken süre: {gerekenAy} ay ({yil} yıl, {kalanAy} ay).");
            }
        }

        /// <summary>
        /// Özyinelemeli (Recursive) olarak her ay bileşik getiri ve düzenli katkıyı ekleyerek
        /// hedefe kaç ayda ulaşılacağını hesaplar.
        /// </summary>
        static int HedefSuresiHesapla(decimal mevcutBakiye, decimal aylikKatki, double aylikOran, decimal hedef, int gecenAy)
        {
            // Durdurma koşulu (Base Case): Hedefe ulaşıldı veya sonsuz döngü koruması (50 yıl)
            if (mevcutBakiye >= hedef || gecenAy >= 600)
            {
                return gecenAy;
            }

            int yeniAy = gecenAy + 1;
            decimal aylikGetiri = mevcutBakiye * (decimal)aylikOran;
            decimal yeniBakiye = mevcutBakiye + aylikGetiri + aylikKatki;

            // İlk 24 ayı ve hedefe ulaşılan son ayı konsola yazdır (ekranı aşırı doldurmamak için)
            if (yeniAy <= 24 || yeniBakiye >= hedef)
            {
                Console.WriteLine($"{yeniAy,2} | {mevcutBakiye,9:N0} | {aylikGetiri,6:N0} | {aylikKatki,5:N0} | {yeniBakiye,14:N2} TL");
            }

            // Kendi kendini çağıran adım (Recursive Step)
            return HedefSuresiHesapla(yeniBakiye, aylikKatki, aylikOran, hedef, yeniAy);
        }

        // Test etmeyi kolaylaştırmak için örnek veriler
        static void OrnekVerileriYukle()
        {
            islemler.Add(new Islem { Tur = "Gelir", Kategori = "Maaş", Aciklama = "Aylık Maaş", Tutar = 45000, Ay = 1 });
            islemler.Add(new Islem { Tur = "Gider", Kategori = "Kira/Konut", Aciklama = "Ev Kirası", Tutar = 15000, Ay = 1 });
            islemler.Add(new Islem { Tur = "Gider", Kategori = "Market/Gıda", Aciklama = "Haftalık Market", Tutar = 3500, Ay = 1 });
            islemler.Add(new Islem { Tur = "Gider", Kategori = "Faturalar", Aciklama = "Elektrik ve İnternet", Tutar = 1200, Ay = 1 });
            islemler.Add(new Islem { Tur = "Gider", Kategori = "Market/Gıda", Aciklama = "Manav ve Kasap", Tutar = 2100, Ay = 2 });
            islemler.Add(new Islem { Tur = "Gider", Kategori = "Eğlence", Aciklama = "Sinema ve Yemek", Tutar = 1500, Ay = 2 });
        }
        static void IslemSil()
        {
            Console.WriteLine("\n--- GELİR / GİDER SİL ---");

            if (islemler.Count == 0)
            {
                Console.WriteLine("Silinecek herhangi bir kayıt bulunamadı.");
                return;
            }

            // Tüm kayıtları sıra numarasıyla listele
            for (int i = 0; i < islemler.Count; i++)
            {
                Islem islem = islemler[i];
                Console.WriteLine($"{i + 1}. [{islem.Ay}. Ay] {islem.Tur,-5} | {islem.Kategori,-12} | {islem.Aciklama,-22} | {islem.Tutar,10:C2}");
            }

            Console.Write("\nSilmek istediğiniz kaydın numarasını girin (İptal için 0): ");
            if (!int.TryParse(Console.ReadLine(), out int secilenNo))
            {
                Console.WriteLine("Geçersiz giriş! Lütfen bir sayı girin.");
                return;
            }

            if (secilenNo == 0)
            {
                Console.WriteLine("Silme işlemi iptal edildi.");
                return;
            }

            if (secilenNo < 1 || secilenNo > islemler.Count)
            {
                Console.WriteLine($"Geçersiz numara! Lütfen 1 ile {islemler.Count} arasında bir değer girin.");
                return;
            }

            Islem silinecek = islemler[secilenNo - 1];
            islemler.RemoveAt(secilenNo - 1);

            Console.WriteLine($"\n[Silindi] '{silinecek.Aciklama}' ({silinecek.Tutar:C2}) kaydı listeden kaldırıldı.");
        }
    }
}