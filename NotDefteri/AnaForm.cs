using System.Windows.Forms;

namespace NotDefteri
{
    public partial class AnaForm : Form
    {
        private static readonly string[] Kategoriler = { "Genel", "Okul", "Kişisel", "İş", "Fikir" };

        public AnaForm()
        {
            InitializeComponent();

            cmbKategori.Items.AddRange(Kategoriler);
            cmbKategoriFiltre.Items.Add("Tümü");
            cmbKategoriFiltre.Items.AddRange(Kategoriler);
            cmbKategoriFiltre.SelectedIndex = 0;
        }
    }
}
