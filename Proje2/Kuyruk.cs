using System;
using System.Collections;

namespace Proje2
{
    /// <summary>Queue yerine non-generik Kuyruk (dairesel dizi).</summary>
    public class Kuyruk : IEnumerable
    {
        private object[] dizi = new object[4];
        private int bas, sayi;

        public int ElemanSayisi { get { return sayi; } }

        public void KuyrugaGir(object eleman)
        {
            if (sayi == dizi.Length)
            {
                object[] yeni = new object[dizi.Length * 2];
                for (int i = 0; i < sayi; i++) yeni[i] = dizi[(bas + i) % dizi.Length];
                dizi = yeni; bas = 0;
            }
            dizi[(bas + sayi) % dizi.Length] = eleman;
            sayi++;
        }

        public object KuyruktanCik()
        {
            if (sayi == 0) throw new InvalidOperationException("Kuyruk bos.");
            object e = dizi[bas];
            dizi[bas] = null;
            bas = (bas + 1) % dizi.Length;
            sayi--;
            return e;
        }

        public object Bak()
        {
            if (sayi == 0) throw new InvalidOperationException("Kuyruk bos.");
            return dizi[bas];
        }

        public void Temizle()
        {
            dizi = new object[4]; bas = 0; sayi = 0;
        }

        public object[] Diziye()
        {
            object[] s = new object[sayi];
            for (int i = 0; i < sayi; i++) s[i] = dizi[(bas + i) % dizi.Length];
            return s;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < sayi; i++) yield return dizi[(bas + i) % dizi.Length];
        }
    }
}

