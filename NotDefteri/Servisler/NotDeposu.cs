using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NotDefteri
{
    public class NotDeposu
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly List<Not> notlar = new List<Not>();

        public string DosyaYolu { get; private set; }

        public IReadOnlyList<Not> Notlar
        {
            get { return notlar; }
        }

        public NotDeposu(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        public static string VarsayilanDosyaYolu()
        {
            string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RenkliNotDefteri");
            return Path.Combine(klasor, "notlar.json");
        }

        public Not YeniNot(string baslik, string icerik)
        {
            var not = new Not { Baslik = baslik, Icerik = icerik };
            notlar.Add(not);
            return not;
        }

        public void Sil(Not not)
        {
            notlar.Remove(not);
        }

        public List<Not> Listele(string aranan, string kategori)
        {
            return notlar
                .Where(n => n.Eslesiyor(aranan))
                .Where(n => string.IsNullOrEmpty(kategori) || kategori == "Tümü" || n.Kategori == kategori)
                .OrderByDescending(n => n.Sabitlendi)
                .ThenByDescending(n => n.DuzenlemeTarihi)
                .ToList();
        }

        public void Kaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu));
            string json = JsonSerializer.Serialize(notlar, JsonAyarlari);
            File.WriteAllText(DosyaYolu, json, Encoding.UTF8);
        }

        public YuklemeSonucu Yukle()
        {
            notlar.Clear();
            if (!File.Exists(DosyaYolu)) return YuklemeSonucu.DosyaYok;

            string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);
            try
            {
                List<Not> okunan = JsonSerializer.Deserialize<List<Not>>(json, JsonAyarlari);
                if (okunan != null)
                {
                    foreach (Not not in okunan.Where(n => n != null))
                    {
                        not.Duzelt();
                        notlar.Add(not);
                    }
                }
                return YuklemeSonucu.Basarili;
            }
            catch (JsonException)
            {
                File.Copy(DosyaYolu, DosyaYolu + ".bozuk", true);
                return YuklemeSonucu.DosyaBozuk;
            }
        }
    }
}
