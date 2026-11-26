using System;
using System.Collections;

namespace Proje4
{
    class Program
    {
        static void Main()
        {
            HashTablo h = new HashTablo();
            h.Ekle("bir", 1); h.Ekle("iki", 2); h.Ekle("uc", 3); h.Ekle("dort", 4);
            for (int i = 0; i < 10; i++) h.Ekle("k" + i, i);
            Console.WriteLine("ElemanSayisi: " + h.ElemanSayisi);
            Console.WriteLine("HashUret(\"bir\"): " + h.HashUret("bir"));
            Console.WriteLine("h[\"iki\"]: " + h["iki"]);
            h.Sil("iki");
            Console.WriteLine("Sil(iki) sonrasi: " + h.ElemanSayisi);
            Console.WriteLine("Anahtarlar: " + string.Join(", ", h.Anahtarlar));
            Console.WriteLine("Degerler: " + string.Join(", ", h.Degerler));
            foreach (DictionaryEntry e in h) Console.Write(e.Key + "=" + e.Value + " ");
            Console.WriteLine();
            h.Temizle();
            Console.WriteLine("Temizle sonrasi: " + h.ElemanSayisi);
        }
    }
}

