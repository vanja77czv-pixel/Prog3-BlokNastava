using System;
using System.Collections.Generic;
using System.IO;

namespace Prog3BlokNastava
{
    public class Ucenik
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Pol { get; set; }
        public string Razred { get; set; }
        public int Odeljenje { get; set; }
        public double Prosek { get; set; }

        public Ucenik(string ime, string prezime, string pol, string razred, int odeljenje, double prosek)
        {
            Ime = ime;
            Prezime = prezime;
            Pol = pol;
            Razred = razred;
            Odeljenje = odeljenje;
            Prosek = prosek;
        }

        // Čitanje svih učenika iz CSV fajla
        public static List<Ucenik> UcitajIzFajla(string putanja)
        {
            var lista = new List<Ucenik>();

            if (!File.Exists(putanja))
                return lista;

            foreach (var linija in File.ReadAllLines(putanja))
            {
                if (string.IsNullOrWhiteSpace(linija)) continue;

                var delovi = linija.Split(',');
                if (delovi.Length < 6) continue;

                try
                {
                    string ime = delovi[0].Trim();
                    string prezime = delovi[1].Trim();
                    string pol = delovi[2].Trim();
                    string razred = delovi[3].Trim();
                    int odeljenje = int.Parse(delovi[4].Trim());
                    double prosek = double.Parse(delovi[5].Trim(),
                        System.Globalization.CultureInfo.InvariantCulture);

                    lista.Add(new Ucenik(ime, prezime, pol, razred, odeljenje, prosek));
                }
                catch
                {
                    // Preskoči neispravne redove
                }
            }

            return lista;
        }

        // Čuvanje liste učenika u CSV fajl
        public static void SacuvajUFajl(string putanja, List<Ucenik> lista)
        {
            var linije = new List<string>();
            foreach (var u in lista)
            {
                linije.Add(string.Format("{0},{1},{2},{3},{4},{5}",
                    u.Ime, u.Prezime, u.Pol, u.Razred, u.Odeljenje,
                    u.Prosek.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            }
            File.WriteAllLines(putanja, linije);
        }

        public override string ToString()
        {
            return string.Format("{0} {1}", Ime, Prezime);
        }
    }
}
