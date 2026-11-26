using System;
using System.Collections;

namespace Proje5
{
    class Program
    {
        static void Main()
        {
            SiraliListe s = new SiraliListe();
            s.Ekle(30, "otuz"); s.Ekle(10, "on"); s.Ekle(20, "yirmi"); s.Ekle(40, "kirk"); s.Ekle(5, "bes");
            Console.WriteLine("ElemanSayisi: " + s.ElemanSayisi);
            Console.WriteLine("Anahtarlar: " + string.Join(", ", s.Anahtarlar));
            Console.WriteLine("Degerler: " + string.Join(", ", s.Degerler));
            Console.WriteLine("HashUret(20): " + s.HashUret(20));
            s.Sil((object)20);
            s.Sil(0);
            foreach (DictionaryEntry e in s) Console.Write(e.Key + "=" + e.Value + " ");
            Console.WriteLine();
            s.Temizle();
            Console.WriteLine("Temizle sonrasi: " + s.ElemanSayisi);
        }
    }
}

