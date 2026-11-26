using System;
using System.Collections;

namespace Proje5
{
    /// <summary>SortedList yerine non-generik SiraliListe (anahtara gore sirali iki dizi).</summary>
    public class SiraliListe : IEnumerable
    {
        private object[] anahtarlar = new object[4];
        private object[] degerler = new object[4];
        private int sayi;

        public int ElemanSayisi { get { return sayi; } }

        public object[] Anahtarlar
        {
            get { object[] s = new object[sayi]; Array.Copy(anahtarlar, s, sayi); return s; }
        }

        public object[] Degerler
        {
            get { object[] s = new object[sayi]; Array.Copy(degerler, s, sayi); return s; }
        }

        // Ikili arama: bulunursa indeks, bulunamazsa ~eklenecekYer
        private int Ara(object anahtar)
        {
            if (anahtar == null) throw new ArgumentNullException("anahtar");
            int lo = 0, hi = sayi - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) / 2;
                int c = ((IComparable)anahtarlar[mid]).CompareTo(anahtar);
                if (c == 0) return mid;
                if (c < 0) lo = mid + 1; else hi = mid - 1;
            }
            return ~lo;
        }

        public int HashUret(object anahtar)
        {
            return anahtar.GetHashCode() & 0x7FFFFFFF;
        }

        public void Ekle(object anahtar, object deger)
        {
            int i = Ara(anahtar);
            if (i >= 0) throw new ArgumentException("Anahtar zaten var.");
            i = ~i;
            if (sayi == anahtarlar.Length)
            {
                Array.Resize(ref anahtarlar, sayi * 2);
                Array.Resize(ref degerler, sayi * 2);
            }
            for (int j = sayi; j > i; j--)
            {
                anahtarlar[j] = anahtarlar[j - 1];
                degerler[j] = degerler[j - 1];
            }
            anahtarlar[i] = anahtar; degerler[i] = deger;
            sayi++;
        }

        // Remove yerine: anahtara gore siler
        public bool Sil(object anahtar)
        {
            int i = Ara(anahtar);
            if (i < 0) return false;
            Sil(i);
            return true;
        }

        // RemoveAt yerine: indekse gore siler
        public void Sil(int index)
        {
            if (index < 0 || index >= sayi) throw new ArgumentOutOfRangeException("index");
            for (int j = index; j < sayi - 1; j++)
            {
                anahtarlar[j] = anahtarlar[j + 1];
                degerler[j] = degerler[j + 1];
            }
            sayi--;
            anahtarlar[sayi] = null; degerler[sayi] = null;
        }

        public object this[object anahtar]
        {
            get
            {
                int i = Ara(anahtar);
                if (i < 0) throw new ArgumentException("Anahtar bulunamadi.");
                return degerler[i];
            }
            set
            {
                int i = Ara(anahtar);
                if (i >= 0) degerler[i] = value; else Ekle(anahtar, value);
            }
        }

        public void Temizle()
        {
            anahtarlar = new object[4]; degerler = new object[4]; sayi = 0;
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < sayi; i++) yield return new DictionaryEntry(anahtarlar[i], degerler[i]);
        }
    }
}

