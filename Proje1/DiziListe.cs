using System;
using System.Collections;

namespace Proje1
{
    /// <summary>ArrayList yerine non-generik DiziListe.</summary>
    public class DiziListe : IEnumerable
    {
        private object[] dizi;
        private int sayi;

        public DiziListe() : this(4) { }

        public DiziListe(int kapasite)
        {
            if (kapasite < 1) kapasite = 4;
            dizi = new object[kapasite];
        }

        public int ElemanSayisi { get { return sayi; } }

        private void KapasiteBuyut()
        {
            if (sayi == dizi.Length)
            {
                object[] yeni = new object[dizi.Length * 2];
                Array.Copy(dizi, yeni, sayi);
                dizi = yeni;
            }
        }

        public void SonaEkle(object eleman)
        {
            KapasiteBuyut();
            dizi[sayi++] = eleman;
        }

        public void ArayaEkle(int index, object eleman)
        {
            if (index < 0 || index > sayi) throw new ArgumentOutOfRangeException("index");
            KapasiteBuyut();
            for (int i = sayi; i > index; i--) dizi[i] = dizi[i - 1];
            dizi[index] = eleman;
            sayi++;
        }

        // Remove yerine: ilk bulunan elemani siler
        public bool Sil(object eleman)
        {
            int i = Bul(eleman);
            if (i < 0) return false;
            Sil(i);
            return true;
        }

        // RemoveAt yerine: verilen indeksteki elemani siler
        public void Sil(int index)
        {
            if (index < 0 || index >= sayi) throw new ArgumentOutOfRangeException("index");
            for (int i = index; i < sayi - 1; i++) dizi[i] = dizi[i + 1];
            dizi[--sayi] = null;
        }

        public bool VarMi(object eleman) { return Bul(eleman) >= 0; }

        public int Bul(object eleman)
        {
            for (int i = 0; i < sayi; i++)
                if (Equals(dizi[i], eleman)) return i;
            return -1;
        }

        public void Temizle()
        {
            Array.Clear(dizi, 0, sayi);
            sayi = 0;
        }

        // Insertion sort; elemanlar IComparable olmalidir
        public void Sirala()
        {
            for (int i = 1; i < sayi; i++)
            {
                object anahtar = dizi[i];
                int j = i - 1;
                while (j >= 0 && ((IComparable)dizi[j]).CompareTo(anahtar) > 0)
                {
                    dizi[j + 1] = dizi[j];
                    j--;
                }
                dizi[j + 1] = anahtar;
            }
        }

        public void TerCevir()
        {
            for (int i = 0, j = sayi - 1; i < j; i++, j--)
            {
                object t = dizi[i]; dizi[i] = dizi[j]; dizi[j] = t;
            }
        }

        public object this[int index]
        {
            get
            {
                if (index < 0 || index >= sayi) throw new ArgumentOutOfRangeException("index");
                return dizi[index];
            }
            set
            {
                if (index < 0 || index >= sayi) throw new ArgumentOutOfRangeException("index");
                dizi[index] = value;
            }
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < sayi; i++) yield return dizi[i];
        }
    }
}

