using System;

namespace Proje3
{
    class Program
    {
        static void Main()
        {
            Yigin y = new Yigin();
            for (int i = 1; i <= 5; i++) y.Doldur(i);
            Console.WriteLine("ElemanSayisi: " + y.ElemanSayisi);
            Console.WriteLine("Bak: " + y.Bak());
            Console.WriteLine("Cek: " + y.Cek());
            Console.WriteLine("Cek: " + y.Cek());
            Console.Write("Numerator: ");
            foreach (object o in y) Console.Write(o + " ");
            Console.WriteLine();
            Console.WriteLine("Diziye: " + string.Join(", ", y.Diziye()));
            y.Temizle();
            Console.WriteLine("Temizle sonrasi: " + y.ElemanSayisi);
        }
    }
}

