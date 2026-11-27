using System;
using System.IO;
using System.Text;

namespace NotDefteri
{
    public static class DisaAktarici
    {
        public static void TxtOlarakKaydet(Not not, string dosyaYolu)
        {
            using (var yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8))
            {
                yazici.WriteLine(not.Baslik);
                yazici.WriteLine(new string('=', Math.Max(10, not.Baslik.Length)));
                yazici.WriteLine("Kategori        : " + not.Kategori);
                yazici.WriteLine("Oluşturulma     : " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine("Son düzenleme   : " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine();
                yazici.WriteLine(not.Icerik);
            }
        }

        public static string DosyaAdiOner(Not not)
        {
            string ad = not.Baslik;
            foreach (char gecersiz in Path.GetInvalidFileNameChars())
                ad = ad.Replace(gecersiz, '_');
            ad = ad.Trim();
            if (ad.Length == 0) ad = "not";
            if (ad.Length > 60) ad = ad.Substring(0, 60);
            return ad + ".txt";
        }
    }
}
