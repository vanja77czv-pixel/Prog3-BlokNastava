using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Prog3BlokNastava
{
    public partial class Form1 : Form
    {
        private List<Knjiga> listaKnjiga  = new List<Knjiga>();
        private string       putanjaFajla;
        private int          odabraniIndeks = -1;

        public Form1()
        {
            InitializeComponent();
            putanjaFajla = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "knjige.csv");
            UcitajPodatke();
        }

        
        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidirajUnos(out string naslov, out string autor, out string zanr,
                               out int godina, out double ocena))
                return;

            listaKnjiga.Add(new Knjiga(naslov, autor, zanr, godina, ocena));
            OsveziListView();
            OcistiFormu();
            MessageBox.Show("Knjiga je uspešno dodata!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

       

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (odabraniIndeks < 0)
            {
                MessageBox.Show("Izaberite knjigu iz liste za izmenu.",
                    "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidirajUnos(out string naslov, out string autor, out string zanr,
                               out int godina, out double ocena))
                return;

            listaKnjiga[odabraniIndeks] = new Knjiga(naslov, autor, zanr, godina, ocena);
            OsveziListView();
            OcistiFormu();
            MessageBox.Show("Podaci knjige su uspešno izmenjeni!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (odabraniIndeks < 0)
            {
                MessageBox.Show("Izaberite knjigu iz liste za brisanje.",
                    "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string naziv = listaKnjiga[odabraniIndeks].ToString();
            var potvrda = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete:\n\"{naziv}\"?",
                "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (potvrda == DialogResult.Yes)
            {
                listaKnjiga.RemoveAt(odabraniIndeks);
                OsveziListView();
                OcistiFormu();
            }
        }

        
        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                Knjiga.SacuvajUFajl(putanjaFajla, listaKnjiga);
                MessageBox.Show($"Podaci sačuvani u:\n{putanjaFajla}",
                    "Sačuvano", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju:\n{ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void UcitajPodatke()
        {
            try
            {
                listaKnjiga = Knjiga.UcitajIzFajla(putanjaFajla);
                OsveziListView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju:\n{ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "CSV fajlovi (*.csv)|*.csv|Svi fajlovi (*.*)|*.*";
                dlg.Title  = "Odaberite CSV fajl sa knjigama";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    putanjaFajla = dlg.FileName;
                    UcitajPodatke();
                    MessageBox.Show($"Učitano {listaKnjiga.Count} knjiga.",
                        "Učitano", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        
        private void btnStatistika_Click(object sender, EventArgs e)
        {
            if (listaKnjiga.Count == 0)
            {
                MessageBox.Show("Nema knjiga u listi.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double ukupno = 0, max = double.MinValue, min = double.MaxValue;
            int    najstarija = int.MaxValue, najnovija = int.MinValue;
            string najcitanija = "", najlosija = "", knjStara = "", knjNova = "";
            var    zanrBrojac = new Dictionary<string, int>();

            foreach (var k in listaKnjiga)
            {
                ukupno += k.Ocena;

                if (k.Ocena > max) { max = k.Ocena; najcitanija = k.Naslov; }
                if (k.Ocena < min) { min = k.Ocena; najlosija   = k.Naslov; }
                if (k.Godina < najstarija) { najstarija = k.Godina; knjStara = k.Naslov; }
                if (k.Godina > najnovija)  { najnovija  = k.Godina; knjNova  = k.Naslov; }

                if (!zanrBrojac.ContainsKey(k.Zanr)) zanrBrojac[k.Zanr] = 0;
                zanrBrojac[k.Zanr]++;
            }

            double prosek = ukupno / listaKnjiga.Count;

            
            string najZanr = ""; int najZanrBroj = 0;
            foreach (var kv in zanrBrojac)
                if (kv.Value > najZanrBroj) { najZanrBroj = kv.Value; najZanr = kv.Key; }

            string zanrovi = "";
            foreach (var kv in zanrBrojac)
                zanrovi += $"\n    • {kv.Key}: {kv.Value}";

            string poruka =
                $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"         STATISTIKA KNJIGA\n" +
                $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                $"  Ukupno knjiga:      {listaKnjiga.Count}\n" +
                $"  Prosečna ocena:     {prosek:F2}\n\n" +
                $"  Najbolje ocenjena:  {najcitanija}  ({max:F2})\n" +
                $"  Najlošije ocenjena: {najlosija}  ({min:F2})\n\n" +
                $"  Najstarija:         {knjStara} ({najstarija})\n" +
                $"  Najnovija:          {knjNova} ({najnovija})\n\n" +
                $"  Najzastupljeniji žanr: {najZanr} ({najZanrBroj} knjiga)\n\n" +
                $"  Knjige po žanrovima:{zanrovi}";

            MessageBox.Show(poruka, "📊 Statistika knjiga",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

      
        private void lvKnjige_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvKnjige.SelectedIndices.Count == 0) { odabraniIndeks = -1; return; }

            odabraniIndeks = lvKnjige.SelectedIndices[0];
            var k = listaKnjiga[odabraniIndeks];

            txtNaslov.Text = k.Naslov;
            txtAutor.Text  = k.Autor;
            txtGodina.Text = k.Godina.ToString();
            txtOcena.Text  = k.Ocena.ToString("F2", CultureInfo.InvariantCulture);

            
            string[] naucni = { "Biografija", "Naučna fantastika" };
            bool jeNaucna = Array.Exists(naucni, z => z == k.Zanr);
            rbBeletristika.Checked = !jeNaucna;
            rbNaucna.Checked       = jeNaucna;

            int zanrIdx = cmbZanr.Items.IndexOf(k.Zanr);
            cmbZanr.SelectedIndex = zanrIdx >= 0 ? zanrIdx : 0;

            
            int decIdx = (k.Godina - 1800) / 10;
            if (decIdx >= 0 && decIdx < cmbDecenija.Items.Count)
                cmbDecenija.SelectedIndex = decIdx;
        }

        
        private void btnOcisti_Click(object sender, EventArgs e) => OcistiFormu();

        private void OsveziListView()
        {
            lvKnjige.Items.Clear();
            foreach (var k in listaKnjiga)
            {
                var item = new ListViewItem(k.Naslov);
                item.SubItems.Add(k.Autor);
                item.SubItems.Add(k.Zanr);
                item.SubItems.Add(k.Godina.ToString());
                item.SubItems.Add(k.Ocena.ToString("F2", CultureInfo.InvariantCulture));
                lvKnjige.Items.Add(item);
            }
        }

        private void OcistiFormu()
        {
            txtNaslov.Clear();
            txtAutor.Clear();
            txtGodina.Clear();
            txtOcena.Clear();
            rbBeletristika.Checked = true;
            cmbZanr.SelectedIndex    = 0;
            cmbDecenija.SelectedIndex = 0;
            odabraniIndeks = -1;
            lvKnjige.SelectedItems.Clear();
        }

        private bool ValidirajUnos(out string naslov, out string autor, out string zanr,
                                   out int godina, out double ocena)
        {
            naslov = txtNaslov.Text.Trim();
            autor  = txtAutor.Text.Trim();
            zanr   = cmbZanr.SelectedItem?.ToString() ?? "Roman";
            godina = 0; ocena = 0;

            if (string.IsNullOrEmpty(naslov))
            {
                MessageBox.Show("Naslov ne sme biti prazan.", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNaslov.Focus(); return false;
            }
            if (string.IsNullOrEmpty(autor))
            {
                MessageBox.Show("Autor ne sme biti prazan.", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAutor.Focus(); return false;
            }
            if (!int.TryParse(txtGodina.Text.Trim(), out godina)
                || godina < 1000 || godina > 2100)
            {
                MessageBox.Show("Godina mora biti broj između 1000 i 2100.", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGodina.Focus(); return false;
            }
            if (!double.TryParse(txtOcena.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out ocena)
                || ocena < 1.0 || ocena > 5.0)
            {
                MessageBox.Show("Ocena mora biti broj između 1.00 i 5.00.", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOcena.Focus(); return false;
            }
            return true;
        }
    }
}
