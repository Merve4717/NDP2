using System;
using System.Collections;

namespace Proje3
{
    /// <summary>Stack yerine non-generik Yigin.</summary>
    public class Yigin : IEnumerable
    {
        private object[] dizi = new object[4];
        private int sayi;

        public int ElemanSayisi { get { return sayi; } }

        public void Doldur(object eleman)
        {
            if (sayi == dizi.Length) Array.Resize(ref dizi, dizi.Length * 2);
            dizi[sayi++] = eleman;
        }

        public object Cek()
        {
            if (sayi == 0) throw new InvalidOperationException("Yigin bos.");
            object e = dizi[--sayi];
            dizi[sayi] = null;
            return e;
        }

        public object Bak()
        {
            if (sayi == 0) throw new InvalidOperationException("Yigin bos.");
            return dizi[sayi - 1];
        }

        public void Temizle()
        {
            dizi = new object[4]; sayi = 0;
        }

        // Stack.ToArray gibi: en ustteki eleman ilk sirada
        public object[] Diziye()
        {
            object[] s = new object[sayi];
            for (int i = 0; i < sayi; i++) s[i] = dizi[sayi - 1 - i];
            return s;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = sayi - 1; i >= 0; i--) yield return dizi[i];
        }
    }
}

