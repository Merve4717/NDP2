using System;

namespace Proje6
{
    class Program
    {
        static void Main()
        {
            Liste<string> l = new Liste<string>();
            l.Ekle("muz"); l.Ekle("elma"); l.Ekle("kiraz");
            l.Ekle(1, "armut");
            Yaz("Baslangic", l);
            Console.WriteLine("ElemanSayisi: " + l.ElemanSayisi);
            Console.WriteLine("VarMi(elma): " + l.VarMi("elma") + ", Bul(kiraz): " + l.Bul("kiraz"));
            l.Sirala(); Yaz("Sirala", l);
            l.TerCevir(); Yaz("TerCevir", l);
            l.Sil("muz"); Yaz("Sil(muz)", l);
            l.Sil(0); Yaz("Sil(index 0)", l);
            l[0] = "uzum"; Yaz("l[0]=uzum", l);

            Liste<int> s = new Liste<int>();
            s.Ekle(3); s.Ekle(1); s.Ekle(2);
            s.Sirala();
            foreach (int x in s) Console.Write(x + " ");
            Console.WriteLine();
            l.Temizle();
            Console.WriteLine("Temizle sonrasi: " + l.ElemanSayisi);
        }

        static void Yaz(string b, Liste<string> l)
        {
            Console.Write(b + ": ");
            foreach (string o in l) Console.Write(o + " ");
            Console.WriteLine();
        }
    }
}

