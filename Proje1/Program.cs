using System;

namespace Proje1
{
    class Program
    {
        static void Main()
        {
            DiziListe l = new DiziListe();
            l.SonaEkle(5); l.SonaEkle(2); l.SonaEkle(9);
            l.ArayaEkle(1, 7);
            Yaz("Baslangic", l);
            Console.WriteLine("ElemanSayisi: " + l.ElemanSayisi);
            Console.WriteLine("VarMi(9): " + l.VarMi(9) + ", Bul(9): " + l.Bul(9));
            l.Sirala(); Yaz("Sirala", l);
            l.TerCevir(); Yaz("TerCevir", l);
            l.Sil(0); Yaz("Sil(index 0)", l);
            l.Sil((object)2); Yaz("Sil(eleman 2)", l);
            l[0] = 100; Yaz("Endeksleyici l[0]=100", l);
            l.Temizle();
            Console.WriteLine("Temizle sonrasi: " + l.ElemanSayisi);
        }

        static void Yaz(string b, DiziListe l)
        {
            Console.Write(b + ": ");
            foreach (object o in l) Console.Write(o + " ");
            Console.WriteLine();
        }
    }
}

