using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
    
    namespace LootLegends
    {
        class Program
        {
            static void Main(string[] args)
            {
                Oyuncu kahraman = OyunuYukle();
                System.Threading.Thread.Sleep(2000);
                while (true)
                {
                    Console.Clear();
                    try
                    {
                        Console.WriteLine(" === LOOT & LEGENDS === ");
                        Console.WriteLine($" Can: {kahraman.Can} | Altın: {kahraman.Altin} | Seviye: {kahraman.Seviye}");
                        Console.WriteLine("1- Arenaya Gir (Savaş)");
                        Console.WriteLine("2- Envanteri Aç");
                        Console.WriteLine("3- Kasa Aç");
                        Console.WriteLine("4- Pazar Yeri");
                        Console.WriteLine("5- Şifacıya Git (Can Yenile)");
                        Console.WriteLine("6- Oyunu Kaydet ve Çık");
                        Console.Write("Seçiminiz: ");
                        int secim = Convert.ToInt32(Console.ReadLine());
                        switch (secim)
                        {
                            case 1:
                                SavasYap(kahraman);
                                break;
                            case 2:
                                if (kahraman.Envanter.Count == 0)
                                {
                                    Console.WriteLine("Envanterin bomboş. Arenaya gidip altın kas veya kasa aç!");
                                }
                                else
                                {
                                    foreach (var esya in kahraman.Envanter)
                                    {
                                        Console.WriteLine($"{esya.Ad} - {esya.Nadirlik} - {esya.Fiyat} Altın");
                                    }
                                }
                                break;
                            case 3:
                                KasaAc(kahraman);
                                break;
                            case 4:
                                PazarYeri(kahraman);
                                break;
                            case 5:
                                if(kahraman.Altin >= 10)
                                {
                                    kahraman.Can = 100;
                                    kahraman.Altin -= 10;
                                    Console.WriteLine("Şifacıya 10 altın ödedin. Canın tamamen yenilendi!");
                                }
                                else
                                {
                                    Console.WriteLine("Şifacı seni kovdu! Arenaya dön ve altın kazanarak geri gel!");
                                }
                                break;
                            case 6:
                                OyunuKaydet(kahraman);
                                Console.WriteLine("Oyundan çıkılıyor... Hoşça Kal!");
                                return;
                            default:
                                Console.WriteLine("Geçersiz seçim, lütfen tekrar deneyin.");
                                break;
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Hata: Lütfen geçerli bir sayı girin.");
                    }

                    Console.WriteLine("\nDevam etmek için ENTER'a basın...");
                    Console.ReadLine();
                }
            }
            public class Oyuncu
            {
                public string Ad { get; set; } = "";
                public int Can { get; set; } = 100;
                public int Altin { get; set; } = 50;
                public int Seviye { get; set; } = 1;
                public List<Esya> Envanter { get; set; } = new List<Esya>();
            }
            public class Esya
            {
                public string Ad { get; set; } = "";
                public string Nadirlik { get; set; } = "";
                public int Fiyat { get; set; }
            }
            static void SavasYap(Oyuncu kahraman)
            {
                Random rnd = new Random();
                Console.WriteLine("Arenaya girdin! Karşına bir Goblin çıktı!");
                int goblinCan = 30;
                while (kahraman.Can > 0 && goblinCan > 0)
                {
                    int hasar = rnd.Next(10, 25);
                    goblinCan -= hasar;
                    Console.WriteLine($"Kahraman {hasar} vurdu. Goblinin canı: {goblinCan}");
                    if (goblinCan <= 0)
                    {
                        Console.WriteLine("Goblin yenildi! Zafer!");
                        kahraman.Seviye += 1;
                        Console.WriteLine($"Seviye Atladın! Yeni Seviye: {kahraman.Seviye}");
                        break;
                    }
                    else
                    {
                        hasar = rnd.Next(5, 15) - kahraman.Seviye;
                        if(hasar < 0) hasar = 0;
                        kahraman.Can -= hasar;
                        Console.WriteLine($"Goblin {hasar} vurdu. Canın: {kahraman.Can}");
                    }
                    System.Threading.Thread.Sleep(1000);
                }
                if (kahraman.Can > 0)
                {
                    Console.WriteLine("Kazandın!");
                    int altin = rnd.Next(10, 30);
                    kahraman.Altin += altin;
                    Esya dusenEsya = new Esya { Ad = "Kırık Goblin Kılıcı", Nadirlik = "Sıradan", Fiyat = 5 };
                    kahraman.Envanter.Add(dusenEsya);
                    Console.WriteLine("Yere bir eşya düştü ve envantere eklendi: " + dusenEsya.Ad);
                }
                else
                {
                    Console.WriteLine("Bayıldın... Ama birileri seni köyüne taşıdı.");
                    kahraman.Can = 20;
                }
            }
            static void KasaAc(Oyuncu kahraman)
            {
                if(kahraman.Altin >= 25)
                {
                    kahraman.Altin -= 25;
                    Console.WriteLine("25 Altın ödedin. Kasa açılıyor...");
                    System.Threading.Thread.Sleep(2000);
                    Random rnd = new Random();
                    int sans = rnd.Next(1, 101);
                    if (sans <= 60)
                    {
                        Esya yeniEsya = new Esya { Ad = "Demir Kılıç", Nadirlik = "Sıradan", Fiyat = 20 };
                        kahraman.Envanter.Add(yeniEsya);
                        Console.WriteLine($"Kutudan {yeniEsya.Nadirlik} bir eşya çıktı: {yeniEsya.Ad}! ");
                    }
                    else if (sans <= 90)
                    {
                        Esya yeniEsya = new Esya { Ad = "Elmas Zırh", Nadirlik = "Nadir", Fiyat = 80 };
                        kahraman.Envanter.Add(yeniEsya);
                        Console.WriteLine($"Kutudan {yeniEsya.Nadirlik} bir eşya çıktı: {yeniEsya.Ad}! ");
                    }
                    else
                    {
                        Esya yeniEsya = new Esya { Ad = "Ejderha Nefesi", Nadirlik = "Efsanevi", Fiyat = 500 };
                        kahraman.Envanter.Add(yeniEsya);
                        Console.WriteLine($"Kutudan {yeniEsya.Nadirlik} bir eşya çıktı: {yeniEsya.Ad}! ");
                    }
                    

                }
                else
                {
                    Console.WriteLine("Yeterli altının yok! Arenaya dön.");
                }
            }
            static void PazarYeri(Oyuncu kahraman)
            {
               while (true)
                {
                    Console.Clear(); // Pazar ekranı her satışta temizlensin
                    Console.WriteLine("=== PAZAR YERİ ===");
                    Console.WriteLine($"Cebindeki Altın: {kahraman.Altin}\n");

                    if (kahraman.Envanter.Count == 0)
                    {
                        Console.WriteLine("Satacak hiçbir şeyin kalmadı! Arenaya dön.");
                        return;
                    }
                    Console.WriteLine("--- SATILACAK EŞYALAR ---");
                    for (int i = 0; i < kahraman.Envanter.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - Eşya: {kahraman.Envanter[i].Ad} | Nadirlik: {kahraman.Envanter[i].Nadirlik} | Fiyat: {kahraman.Envanter[i].Fiyat} Altın");
                    }
                    try
                    {
                        Console.Write("\nSatmak istediğiniz eşyanın numarasını girin (Çıkış için 0): ");
                        int secim = Convert.ToInt32(Console.ReadLine());

                        if (secim == 0)
                        {
                            Console.WriteLine("Pazardan çıkılıyor...");
                            return;
                        }
                        else if (secim > 0 && secim <= kahraman.Envanter.Count)
                        {
                            Esya satilacakEsya = kahraman.Envanter[secim - 1];
                            kahraman.Altin += satilacakEsya.Fiyat;
                            kahraman.Envanter.RemoveAt(secim - 1);
                            
                            Console.WriteLine($"\nTebrikler! {satilacakEsya.Ad} eşyasını {satilacakEsya.Fiyat} altına sattın!");
                            Console.WriteLine("Devam etmek için ENTER'a basın...");
                            Console.ReadLine();
                        }
                        else
                        {
                            Console.WriteLine("\nHatalı numara girdin! Öyle bir eşya yok.");
                            Console.WriteLine("Devam etmek için ENTER'a basın...");
                            Console.ReadLine();
                        }
                    }
                    catch
                    {
                        Console.WriteLine("\nHata: Lütfen geçerli bir sayı girin.");
                        Console.WriteLine("Devam etmek için ENTER'a basın...");
                        Console.ReadLine();
                    }
                }
            }
            static void OyunuKaydet(Oyuncu kahraman)
            {
                string json = JsonSerializer.Serialize(kahraman);
                File.WriteAllText("kayit.json", json);
                Console.WriteLine("Oyun başarıyla kaydedildi!");
            }
            static Oyuncu OyunuYukle()
            {
                try
                {
                    string okunanJson = File.ReadAllText("kayit.json");
                    Oyuncu? yuklenenKarakter = JsonSerializer.Deserialize<Oyuncu>(okunanJson);
                    if (yuklenenKarakter == null)
                    {
                        Console.WriteLine("Kayıt dosyası bozuk, yeni oyuna başlanıyor...");
                        return new Oyuncu();
                    }

                    Console.WriteLine("Kayıt başarıyla yüklendi! Kaldığın yerden devam ediyorsun...");
                    return yuklenenKarakter;
                }
                catch
                {
                    Console.WriteLine("Kayıt bulunamadı, yeni oyuna başlanıyor...");
                    return new Oyuncu();
                }
                
            }
        }
    }