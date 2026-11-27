using System;

namespace NotDefteri
{
    public class Not
    {
        public Guid Id { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public string Kategori { get; set; }
        public NotRengi Renk { get; set; }
        public bool Sabitlendi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        public Not()
        {
            Id = Guid.NewGuid();
            Baslik = "";
            Icerik = "";
            Kategori = "Genel";
            Renk = NotRengi.Sari;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        public string Onizleme
        {
            get
            {
                foreach (string satir in Icerik.Split('\n'))
                {
                    string temiz = satir.Trim();
                    if (temiz.Length == 0) continue;
                    return temiz.Length > 45 ? temiz.Substring(0, 45) + "..." : temiz;
                }
                return "(boş not)";
            }
        }

        public bool Eslesiyor(string aranan)
        {
            if (string.IsNullOrWhiteSpace(aranan)) return true;
            return Baslik.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0
                || Icerik.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        public void Duzelt()
        {
            if (Baslik == null) Baslik = "";
            if (Icerik == null) Icerik = "";
            if (string.IsNullOrEmpty(Kategori)) Kategori = "Genel";
            if (Id == Guid.Empty) Id = Guid.NewGuid();
        }

        public override string ToString()
        {
            return Baslik;
        }
    }
}
