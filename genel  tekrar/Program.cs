using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace genel__tekrar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string customerName, customerSurname, phone, email, district, city;
            //customerName = "Ali";
            //customerSurname = "Yılmaz";
            //phone = "52456847847";
            //email= "noordzee@com.tr";
            //district = "Muğla";
            //city = "Marmaris";
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine(" *******Rezervasyon Edilen Müşteri Bilgileri******* ");
            //Console.WriteLine("--------------------------------------------------");
            //Console.WriteLine("Müşteri :" + customerName);
            //Console.WriteLine("İletişim:" + phone+ "|" + email);
            //Console.WriteLine("Adres:" + district + "|" + city);
            //Console.WriteLine("--------------------------------------------------");

            //double elmakilo, portakalkilo;
            //double elmaprice, portakalprice;
            //elmaprice = 25.5;
            //portakalprice = 30;
            //Console.WriteLine("****** Acer Mağazasına Hoşgeldiniz *******");
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine("Ürünlerin Listesi Aşağıdadır:");
            //Console.WriteLine("Elma:25,5 TL");
            //Console.WriteLine("Portakal:30 TL");
            //Console.WriteLine("Lütfen Almak istediğiniz Ürünlerin kg cinsinden miktarını giriniz:");
            //Console.WriteLine("Kaç Kilo Elma Aldınız:");
            //elmakilo =double.Parse(Console.ReadLine());
            //Console.WriteLine("Kaç Kilo Portakal Aldınız:");
            //portakalkilo=double.Parse(Console.ReadLine());

            //double totalvalueelma = elmaprice * elmakilo;
            //double totalvalueportakal = portakalprice * portakalkilo;
            //double toplamtutar = totalvalueportakal + totalvalueelma;
            //Console.WriteLine("********* Alışveris Detayı************");
            //Console.WriteLine("Alınan Elma Miktarı :" + elmakilo + "KG-TUTARI:" + totalvalueelma+"TL");
            //Console.WriteLine("Alınan Portakal Miktarı :" + portakalkilo + "KG-TUTARI:" + totalvalueportakal + "TL");
            //Console.WriteLine("--------------------------------------------------");
            //Console.WriteLine("Toplam Ödenecek Tutar:" + toplamtutar+"TL");

            //double vizenotu, finalnotu, ortalama;

            //Console.WriteLine(" ** Öğrenci Sistemine Hoşgeldiniz***");
            //Console.WriteLine(" Lütfen Vize Notunuzu Giriniz:");
            //vizenotu = double.Parse(Console.ReadLine());
            //Console.WriteLine(" Lütfen Final Notunuzu Giriniz:");
            //finalnotu = double.Parse(Console.ReadLine());
            //ortalama = (vizenotu * 0.40) + (finalnotu * 0.60);
            //Console.WriteLine("ORTALAMA NOT:" + ortalama);
            //if (ortalama >= 50 && ortalama < 70)
            //{
            //    Console.WriteLine("Tebrikler Geçtiniz ( Harf Notu: C)");
            //}
            //if (ortalama <=49)
            //{
            //    Console.WriteLine("Dersten Kaldınız (Ders Tekrarı)");
            //}
            //if (ortalama >=70 && ortalama < 85)
            //{
            //    Console.WriteLine("Tebrikler İyi Dereceyle Geçtiniz ( Harf Notu: B)");
            //}
            //if (ortalama >= 85 && ortalama <= 100)
            //{
            //    Console.WriteLine("Tebrikler Üstün Dereceyle Geçtiniz ( Harf Notu: A)");
            //}

            //Console.Read();
            //double vizenotu, finalnotu, ortalama;

            //Console.WriteLine(" ** Öğrenci Sistemine Hoşgeldiniz ***");
            //Console.WriteLine(" Lütfen Vize Notunuzu Giriniz:");
            //vizenotu = double.Parse(Console.ReadLine());

            //Console.WriteLine(" Lütfen Final Notunuzu Giriniz:");
            //finalnotu = double.Parse(Console.ReadLine());

            //ortalama = (vizenotu * 0.40) + (finalnotu * 0.60);
            //Console.WriteLine("ORTALAMA NOT: " + ortalama);

            //if (vizenotu < 0 || vizenotu > 100 || finalnotu < 0 || finalnotu > 100)
            //{
            //    Console.WriteLine("HATA: Vize ve Final notları 0 ile 100 arasında olmalıdır!");
            //}
            //else
            //{
            //    // Hesaplama ve kontrol blokları sadece geçerli not girildiyse çalışır
            //    ortalama = (vizenotu * 0.40) + (finalnotu * 0.60);
            //    Console.WriteLine("ORTALAMA NOT: " + ortalama);

            //    if (ortalama >= 85)
            //    {
            //        Console.WriteLine("Tebrikler Üstün Dereceyle Geçtiniz (Harf Notu: A)");
            //    }
            //    else if (ortalama >= 70)
            //    {
            //        Console.WriteLine("Tebrikler İyi Dereceyle Geçtiniz (Harf Notu: B)");
            //    }
            //    else if (ortalama >= 50)
            //    {
            //        Console.WriteLine("Tebrikler Geçtiniz (Harf Notu: C)");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Dersten Kaldınız (Ders Tekrarı)");
            //    }
            //}
            //Console.Read();
            //Console.WriteLine("Lütfen bir sınır sayı giriniz:");
            //int limit = int.Parse(Console.ReadLine());
            //Console.WriteLine($"/n---1'den {limit} Sayısına kadar hem 3'e hem 5'e Bölünen Sayılar ----");
            //for(int i=1; i<=limit; i++)
            //{
            //    if (i % 3 == 0 && i % 5 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            //for (int i = 0; i <= 10; i++)
            //{
            //    Console.WriteLine(i);
            //}
            //int suMiktarı = 0;
            //while (suMiktarı <100)
            //{
            //    Console.WriteLine("Su akıyor....Şu anki seviye : %" + suMiktarı);
            //    suMiktarı += 20;
            //}
            //Console.WriteLine("Şise Doldu");
            //int i = 0;
            //while (i <= 100 )
            //{
            //    Console.WriteLine(i);
            //    i += 2;

            //}
            //2- while döngüsü kullanımı 
            //Console.Write("Lütfen bir sınır sayısı giriniz: ");
            //int limit = int.Parse(Console.ReadLine());

            //Console.WriteLine($"\n--- 1'den {limit} Sayısına Kadar Hem 3'e Hem 5'e Bölünen Sayılar ---");

            //// 1. FOR DÖNGÜSÜ KULLANIMI
            //for (int i = 1; i <= limit; i++)
            //{
            //    // Hem 3'e hem de 5'e tam bölünme kontrolü (% modu alma operatörüdür)
            //    if (i % 3 == 0 && i % 5 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //Console.WriteLine($"\n--- 1'den {limit} Sayısına Kadar Olan Tüm Sayıların Toplamı ---");
            //int sayac = 1;
            //int toplam = 0;
            //while (sayac <= limit)
            //{
            //    toplam += sayac;
            //    sayac++;
            //}
            //Console.WriteLine($"1 den {limit} sayısına  kadar olan  sayıların toplamı:" + toplam);
            //Console.Read();
            Console.WriteLine("Lütfen Girmek istediğiniz Üçgenin satır sayısını giriniz");
            int satirSayisi=int.Parse(Console.ReadLine());
            for (int i = 1; i<= satirSayisi; i++)
            {
                for (int j = 1; j <= i; j++) 
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.Read();

        }
    }
}
