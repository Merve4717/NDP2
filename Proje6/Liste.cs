using System;
using System.Collections;
using System.Collections.Generic;

namespace Proje6
{
    /// <summary>List&lt;T&gt; yerine generik Liste.</summary>
    public class Liste<T> : IEnumerable<T>
    {
        private T[] dizi;
        private int sayi;

        public Liste() : this(4) { }

        public Liste(int kapasite)
        {
            if (kapasite < 1) kapasite = 4;
            dizi = new T[kapasite];
        }

        public int ElemanSayisi { get { return sayi; } }

        private void KapasiteBuyut()
        {
            if (sayi == dizi.Length) Array.Resize(ref dizi, dizi.Length * 2);
        }

        // Add yerine
        public void Ekle(T eleman)
        {
            KapasiteBuyut();
            dizi[sayi++] = eleman;
        }

        // Insert yerine
        public void Ekle(int index, T eleman)
        {
            if (index < 0 || index > sayi) throw new ArgumentOutOfRangeException("index");
            KapasiteBuyut();
            for (int i = sayi; i > index; i--) dizi[i] = dizi[i - 1];
            dizi[index] = eleman;
            sayi++;
        }

        // Remove yerine
        public bool Sil(T eleman)
        {
            int i = Bul(eleman);
            if (i < 0) return false;
            Sil(i);
            return true;
        }

        // RemoveAt yerine
        public void Sil(int index)
        {
            if (index < 0 || index >= sayi) throw new ArgumentOutOfRangeException("index");
            for (int i = index; i < sayi - 1; i++) dizi[i] = dizi[i + 1];
            dizi[--sayi] = default(T);
        }

        public bool VarMi(T eleman) { return Bul(eleman) >= 0; }

        public int Bul(T eleman)
        {
            EqualityComparer<T> c = EqualityComparer<T>.Default;
            for (int i = 0; i < sayi; i++)
                if (c.Equals(dizi[i], eleman)) return i;
            return -1;
        }

        public void Temizle()
        {
            Array.Clear(dizi, 0, sayi);
            sayi = 0;
        }

        // Insertion sort
        public void Sirala()
        {
            Comparer<T> c = Comparer<T>.Default;
            for (int i = 1; i < sayi; i++)
            {
                T anahtar = dizi[i];
                int j = i - 1;
                while (j >= 0 && c.Compare(dizi[j], anahtar) > 0)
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
                T t = dizi[i]; dizi[i] = dizi[j]; dizi[j] = t;
            }
        }

        public T this[int index]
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

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < sayi; i++) yield return dizi[i];
        }

        IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
    }
}

