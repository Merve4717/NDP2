using System;
using System.Collections;

namespace Proje4
{
    /// <summary>Hashtable yerine non-generik HashTablo (zincirleme / separate chaining).</summary>
    public class HashTablo : IEnumerable
    {
        private class Dugum
        {
            public object Anahtar, Deger;
            public Dugum Sonraki;
        }

        private Dugum[] kovalar = new Dugum[8];
        private int sayi;

        public int ElemanSayisi { get { return sayi; } }

        public object[] Anahtarlar
        {
            get
            {
                object[] s = new object[sayi]; int n = 0;
                foreach (Dugum d in kovalar) for (Dugum x = d; x != null; x = x.Sonraki) s[n++] = x.Anahtar;
                return s;
            }
        }

        public object[] Degerler
        {
            get
            {
                object[] s = new object[sayi]; int n = 0;
                foreach (Dugum d in kovalar) for (Dugum x = d; x != null; x = x.Sonraki) s[n++] = x.Deger;
                return s;
            }
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null) throw new ArgumentNullException("anahtar");
            return (anahtar.GetHashCode() & 0x7FFFFFFF) % kovalar.Length;
        }

        public void Ekle(object anahtar, object deger)
        {
            if (Bul(anahtar) != null) throw new ArgumentException("Anahtar zaten var.");
            if (sayi >= kovalar.Length * 3 / 4) Genislet();
            int h = HashUret(anahtar);
            kovalar[h] = new Dugum { Anahtar = anahtar, Deger = deger, Sonraki = kovalar[h] };
            sayi++;
        }

        private void Genislet()
        {
            Dugum[] eski = kovalar;
            kovalar = new Dugum[eski.Length * 2];
            foreach (Dugum d in eski)
                for (Dugum x = d; x != null; )
                {
                    Dugum sonraki = x.Sonraki;
                    int h = HashUret(x.Anahtar);
                    x.Sonraki = kovalar[h]; kovalar[h] = x;
                    x = sonraki;
                }
        }

        private Dugum Bul(object anahtar)
        {
            for (Dugum x = kovalar[HashUret(anahtar)]; x != null; x = x.Sonraki)
                if (x.Anahtar.Equals(anahtar)) return x;
            return null;
        }

        public bool Sil(object anahtar)
        {
            int h = HashUret(anahtar);
            Dugum onceki = null;
            for (Dugum x = kovalar[h]; x != null; onceki = x, x = x.Sonraki)
                if (x.Anahtar.Equals(anahtar))
                {
                    if (onceki == null) kovalar[h] = x.Sonraki; else onceki.Sonraki = x.Sonraki;
                    sayi--;
                    return true;
                }
            return false;
        }

        public bool AnahtarVarMi(object anahtar) { return Bul(anahtar) != null; }

        public object this[object anahtar]
        {
            get
            {
                Dugum d = Bul(anahtar);
                if (d == null) throw new ArgumentException("Anahtar bulunamadi.");
                return d.Deger;
            }
            set
            {
                Dugum d = Bul(anahtar);
                if (d != null) d.Deger = value; else Ekle(anahtar, value);
            }
        }

        public void Temizle()
        {
            kovalar = new Dugum[8]; sayi = 0;
        }

        public IEnumerator GetEnumerator()
        {
            foreach (Dugum d in kovalar)
                for (Dugum x = d; x != null; x = x.Sonraki)
                    yield return new DictionaryEntry(x.Anahtar, x.Deger);
        }
    }
}

