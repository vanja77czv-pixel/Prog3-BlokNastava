using System.Drawing;
using System.Windows.Forms;

namespace Prog3BlokNastava
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            
            lblNaslov      = new Label();
            lblAutorLabel  = new Label();
            lblZanrLabel   = new Label();
            lblGodinaLabel = new Label();
            lblOcenaLabel  = new Label();
            lblTipLabel    = new Label();

            txtNaslov  = new TextBox();
            txtAutor   = new TextBox();
            txtGodina  = new TextBox();
            txtOcena   = new TextBox();

            rbBeletristika  = new RadioButton();
            rbNaucna        = new RadioButton();

            cmbZanr    = new ComboBox();
            cmbDecenija = new ComboBox();

            btnDodaj   = new Button();
            btnIzmeni  = new Button();
            btnObrisi  = new Button();
            btnSacuvaj = new Button();
            btnUcitaj  = new Button();
            btnStatistika = new Button();
            btnOcisti  = new Button();

            lvKnjige   = new ListView();

            grpUnos    = new GroupBox();
            grpAkcije  = new GroupBox();
            lblPotpis  = new Label();

            grpUnos.SuspendLayout();
            grpAkcije.SuspendLayout();
            SuspendLayout();

            
            Text            = "Evidencija Knjiga";
            Size            = new Size(960, 680);
            MinimumSize     = new Size(960, 680);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = Color.FromArgb(260, 237, 250);
            Font            = new Font("Segoe UI", 9F);

            
            lblNaslov.Text      = "  Evidencija Knjiga";
            lblNaslov.Font      = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.FromArgb(25, 55, 110);
            lblNaslov.Location  = new Point(18, 12);
            lblNaslov.AutoSize  = true;

            
            lblPotpis.Text      = "Tašlić Vanja, III2";   
            lblPotpis.Font      = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblPotpis.ForeColor = Color.FromArgb(100, 116, 139);
            lblPotpis.Anchor    = AnchorStyles.Top | AnchorStyles.Right;
            lblPotpis.Location  = new Point(730, 20);
            lblPotpis.Size      = new Size(210, 20);
            lblPotpis.TextAlign = ContentAlignment.MiddleRight;

            
            grpUnos.Text      = "Unos podataka";
            grpUnos.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpUnos.ForeColor = Color.FromArgb(25, 55, 110);
            grpUnos.Location  = new Point(18, 55);
            grpUnos.Size      = new Size(400, 330);
            grpUnos.BackColor = Color.White;

            int lx = 15, cx = 130, cw = 255, row = 28, gap = 38;

           
            MakeLabel(lblNaslov = new Label(), "Naslov:", lx, row);
            txtNaslov.Location = new Point(cx, row - 3); txtNaslov.Size = new Size(cw, 23);

            
            row += gap;
            MakeLabel(lblAutorLabel, "Autor:", lx, row);
            txtAutor.Location = new Point(cx, row - 3); txtAutor.Size = new Size(cw, 23);


            row += gap;
            MakeLabel(lblTipLabel, "Tip:", lx, row);
            rbBeletristika.Text     = "Beletristika";
            rbBeletristika.Location = new Point(cx, row - 2);
            rbBeletristika.Size     = new Size(110, 23);
            rbBeletristika.Checked  = true;
            rbNaucna.Text           = "Naučna";
            rbNaucna.Location       = new Point(cx + 115, row - 2);
            rbNaucna.Size           = new Size(90, 23);

            
            row += gap;
            MakeLabel(lblZanrLabel, "Žanr:", lx, row);
            cmbZanr.Location      = new Point(cx, row - 3);
            cmbZanr.Size          = new Size(cw, 23);
            cmbZanr.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbZanr.Items.AddRange(new object[] {
                "Roman", "Distopija", "Fantastika", "Bajka",
                "Triler", "Horor", "Biografija", "Poezija", "Naučna fantastika" });
            cmbZanr.SelectedIndex = 0;

            
            row += gap;
            MakeLabel(lblGodinaLabel, "Godina:", lx, row);
            txtGodina.Location = new Point(cx, row - 3);
            txtGodina.Size     = new Size(120, 23);

            cmbDecenija.Location      = new Point(cx + 130, row - 3);
            cmbDecenija.Size          = new Size(cw - 130, 23);
            cmbDecenija.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int g = 1800; g <= 2020; g += 10)
                cmbDecenija.Items.Add(g + "-ih");
            cmbDecenija.SelectedIndex = 0;

            
            row += gap;
            MakeLabel(lblOcenaLabel, "Ocena (1-5):", lx, row);
            txtOcena.Location = new Point(cx, row - 3);
            txtOcena.Size     = new Size(cw, 23);

            
            row += gap + 8;
            StyleBtn(btnDodaj,  " Dodaj",   Color.FromArgb(34, 197, 94),  lx,       row, 115, 32);
            StyleBtn(btnIzmeni, " Izmeni",  Color.FromArgb(59, 130, 246), lx + 125, row, 115, 32);
            StyleBtn(btnOcisti, " Očisti",  Color.FromArgb(100,116,139),  lx + 250, row, 115, 32);

            btnDodaj.Click  += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnOcisti.Click += btnOcisti_Click;

            grpUnos.Controls.AddRange(new Control[] {
                lblNaslov, txtNaslov,
                lblAutorLabel, txtAutor,
                lblTipLabel, rbBeletristika, rbNaucna,
                lblZanrLabel, cmbZanr,
                lblGodinaLabel, txtGodina, cmbDecenija,
                lblOcenaLabel, txtOcena,
                btnDodaj, btnIzmeni, btnOcisti });


            grpAkcije.Text      = "Upravljanje podacima";
            grpAkcije.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpAkcije.ForeColor = Color.FromArgb(25, 55, 110);
            grpAkcije.Location  = new Point(18, 400);
            grpAkcije.Size      = new Size(400, 145);
            grpAkcije.BackColor = Color.White;

            StyleBtn(btnObrisi,     " Obriši",         Color.FromArgb(239,68,68),    15,  35, 180, 36);
            StyleBtn(btnStatistika, " Statistika",      Color.FromArgb(168,85,247),   205, 35, 180, 36);
            StyleBtn(btnSacuvaj,    " Sačuvaj u fajl",  Color.FromArgb(234,179,8),    15,  85, 180, 36);
            StyleBtn(btnUcitaj,     " Učitaj iz fajla", Color.FromArgb(20,184,166),   205, 85, 180, 36);
            btnSacuvaj.ForeColor = Color.FromArgb(30, 30, 30);

            btnObrisi.Click     += btnObrisi_Click;
            btnStatistika.Click += btnStatistika_Click;
            btnSacuvaj.Click    += btnSacuvaj_Click;
            btnUcitaj.Click     += btnUcitaj_Click;

            grpAkcije.Controls.AddRange(new Control[] {
                btnObrisi, btnStatistika, btnSacuvaj, btnUcitaj });

            
            lvKnjige.Location  = new Point(435, 55);
            lvKnjige.Size      = new Size(500, 565);
            lvKnjige.View      = View.Details;
            lvKnjige.FullRowSelect = true;
            lvKnjige.GridLines = true;
            lvKnjige.BackColor = Color.White;
            lvKnjige.Font      = new Font("Segoe UI", 9F);
            lvKnjige.Columns.Add("Naslov",  170, HorizontalAlignment.Left);
            lvKnjige.Columns.Add("Autor",   140, HorizontalAlignment.Left);
            lvKnjige.Columns.Add("Žanr",     80, HorizontalAlignment.Left);
            lvKnjige.Columns.Add("Godina",   60, HorizontalAlignment.Center);
            lvKnjige.Columns.Add("Ocena",    50, HorizontalAlignment.Right);
            lvKnjige.SelectedIndexChanged += lvKnjige_SelectedIndexChanged;

            
            Controls.AddRange(new Control[] {
                lblNaslov, lblPotpis,
                grpUnos, grpAkcije,
                lvKnjige });

            grpUnos.ResumeLayout(false);
            grpAkcije.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        
        private void MakeLabel(Label lbl, string text, int x, int y)
        {
            lbl.Text     = text;
            lbl.Location = new Point(x, y);
            lbl.Size     = new Size(110, 23);
            lbl.Font     = new Font("Segoe UI", 9F);
        }

        private void StyleBtn(Button btn, string text, Color bg, int x, int y, int w, int h)
        {
            btn.Text      = text;
            btn.Location  = new Point(x, y);
            btn.Size      = new Size(w, h);
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor    = Cursors.Hand;
        }

        
        private Label     lblNaslov, lblAutorLabel, lblZanrLabel,
                          lblGodinaLabel, lblOcenaLabel, lblTipLabel, lblPotpis;
        private TextBox   txtNaslov, txtAutor, txtGodina, txtOcena;
        private RadioButton rbBeletristika, rbNaucna;
        private ComboBox  cmbZanr, cmbDecenija;
        private Button    btnDodaj, btnIzmeni, btnOcisti,
                          btnObrisi, btnSacuvaj, btnUcitaj, btnStatistika;
        private ListView  lvKnjige;
        private GroupBox  grpUnos, grpAkcije;
    }
}
