using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Otomat Makinesi");

            string[] urunler = new string[3];
            urunler[0] = "fanta - 40 TL";
            urunler[1] = "cola - 40 TL";
            urunler[2] = "çikolata - 30 TL";

            int[] sayilar = { 1, 2, 3, };
            {
                Console.WriteLine("Admin Panel");
                string[] ekleUrun = new string[6] { "kurabiye", "kraker", "gazoz", "su", "kek", "biskuvi"    };
                
                int[] yeniSayilar = new int[] { 4, 5, 6, 7, 8, 9 };

                Console.WriteLine("Eklemek istediğiniz ürünü tuşlayınız;");
                int eklenen = Convert.ToInt32(Console.ReadLine());
               
                if (eklenen >= 4 && eklenen <= 9)
                {
                    Array.Copy(ekleUrun, 0, urunler , 4 ,9);
                    Console.WriteLine("yeni ürün eklendi: " + ekleUrun[eklenen - 4]);
                }
                else
                {
                    Console.WriteLine("geçersiz seçim, lütfen tekrar deneyiniz");
                }
                
            Array.Resize(ref sayilar, sayilar.Length + 9);
                for (int i = 0; i < urunler.Length; i++)
                {
                    Console.WriteLine(sayilar[i] + "-" + urunler[i]);
                }
            Array.Clear(urunler, 0, 9);
                for (int i = 0; i < urunler.Length; i++)
            {
                 Console.WriteLine(sayilar[i]);
            }

            Array.ForEach(urunler, item => Console.WriteLine(item)); 

             

            }
            Console.WriteLine("istediğiniz  ürünü tuşlayınız");
            string secim = Console.ReadLine();
            int attempts = 0;
            while (true)
            {
                Console.WriteLine("Para giriniz");
                int ucret = Convert.ToInt32(Console.ReadLine());
                if (secim == "1")
                {
                    Console.WriteLine("fanta seçtiniz");
                    Console.WriteLine("ücreti giriniz- 40 tl:");
                    
                    if (ucret == 40)
                    {
                        Console.WriteLine("işleminiz tamamlandı, afiyet olsun");
                        attempts++;
                    }
                    else if (ucret > 40)
                    {
                        int bakiye = ucret - 40;
                        Console.WriteLine("işleminiz tamamlandı, para üstü: " + bakiye + " tl, afiyet olsun");
                         attempts++;    
                    }
                    else if (ucret < 40)
                    {
                        Console.WriteLine("eksik tutar eklemek için 1'i tuşlayınız");
                        int eksiktutar = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("İade için 2'yi tuşlayınız");
                        int iade = Convert.ToInt32(Console.ReadLine());

                    }
                    else
                    {
                        Console.WriteLine("paranız iade ediliyor");
                        Console.WriteLine("yetersiz bakiye, lütfen tekrar deneyiniz");
                    }
                    break;
                }
                else if (secim == "2")
                {

                    Console.WriteLine("cola seçtiniz");
                    Console.WriteLine("ücreti giriniz- 40 tl:");
                    
                    if (ucret == 40)
                    {
                        Console.WriteLine("işleminiz tamamlandı, afiyet olsun");
                        attempts++;
                    }
                    else if (ucret > 40)
                    {
                        int bakiye = ucret - 40;
                        Console.WriteLine("işleminiz tamamlandı, para üstü: " + bakiye + " tl, afiyet olsun");
                         attempts++;
                    }
                    else if (ucret < 40)
                    {
                        Console.WriteLine("eksik tutar eklemek için 1'i tuşlayınız");
                        int eksiktutar = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("İade için 2'yi tuşlayınız");
                        int iade = Convert.ToInt32(Console.ReadLine());
                        

                    }
                    else
                    {
                        Console.WriteLine("paranız iade ediliyor");
                        Console.WriteLine("yetersiz bakiye, lütfen tekrar deneyiniz");

                    }
                    break;
                }

                else if (secim == "3")
                {
                   
                        Console.WriteLine("çikolata seçtiniz");
                        Console.WriteLine("ücreti giriniz- 30 tl:");
                        
                        if (ucret == 30)
                        {
                            Console.WriteLine("işleminiz tamamlandı, afiyet olsun");
                            attempts++;
                    }
                        else if (ucret > 30)
                        {
                            int bakiye = ucret - 30;
                            Console.WriteLine("işleminiz tamamlandı, para üstü: " + bakiye + " tl, afiyet olsun");
                      attempts++;
                    }
                        else if (ucret < 30)
                        {
                            Console.WriteLine("eksik tutar eklemek için 1'i tuşlayınız");
                            int eksiktutar = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("İade için 2'yi tuşlayınız");
                            int iade = Convert.ToInt32(Console.ReadLine());

                        }
                        else
                        {
                            Console.WriteLine("paranız iade ediliyor");
                            Console.WriteLine("yetersiz bakiye, lütfen tekrar deneyiniz");
                        }
                        break;
                    }
                else
                {
                    Console.WriteLine("geçersiz seçim, lütfen tekrar deneyiniz");
                    secim = Console.ReadLine();

                    
                }
             int gunsonu = attempts ;
                Console.WriteLine("gün sonu toplam işlem sayısı: " + gunsonu);
            }

        }
    }
}
