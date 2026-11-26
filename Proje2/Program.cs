using System;

namespace Proje2
{
    class Program
    {
        static void Main()
        {
            Kuyruk k = new Kuyruk();
            for (int i = 1; i <= 6; i++) k.KuyrugaGir(i * 10);
            Console.WriteLine("ElemanSayisi: " + k.ElemanSayisi);
            Console.WriteLine("Bak: " + k.Bak());
            Console.WriteLine("KuyruktanCik: " + k.KuyruktanCik());
            Console.WriteLine("KuyruktanCik: " + k.KuyruktanCik());
            k.KuyrugaGir(70);
            Console.Write("Numerator: ");
            foreach (object o in k) Console.Write(o + " ");
            Console.WriteLine();
            Console.WriteLine("Diziye: " + string.Join(", ", k.Diziye()));
            k.Temizle();
            Console.WriteLine("Temizle sonrasi: " + k.ElemanSayisi);
        }
    }
}

