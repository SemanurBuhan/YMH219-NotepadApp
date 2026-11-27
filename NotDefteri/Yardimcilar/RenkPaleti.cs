using System.Drawing;

namespace NotDefteri
{
    public static class RenkPaleti
    {
        public static Color Arkaplan(NotRengi renk)
        {
            switch (renk)
            {
                case NotRengi.Pembe: return Color.FromArgb(255, 222, 235);
                case NotRengi.Mavi: return Color.FromArgb(214, 236, 255);
                case NotRengi.Yesil: return Color.FromArgb(220, 246, 220);
                case NotRengi.Mor: return Color.FromArgb(234, 226, 255);
                default: return Color.FromArgb(255, 246, 190);
            }
        }

        public static Color Vurgu(NotRengi renk)
        {
            switch (renk)
            {
                case NotRengi.Pembe: return Color.FromArgb(240, 128, 170);
                case NotRengi.Mavi: return Color.FromArgb(96, 160, 235);
                case NotRengi.Yesil: return Color.FromArgb(96, 190, 110);
                case NotRengi.Mor: return Color.FromArgb(150, 120, 225);
                default: return Color.FromArgb(240, 196, 60);
            }
        }

        public static string Ad(NotRengi renk)
        {
            switch (renk)
            {
                case NotRengi.Pembe: return "Pembe";
                case NotRengi.Mavi: return "Mavi";
                case NotRengi.Yesil: return "Yeşil";
                case NotRengi.Mor: return "Mor";
                default: return "Sarı";
            }
        }
    }
}
