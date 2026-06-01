using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Prog3BlokNastava
{
    public class Knjiga
    {
        public string Naslov    { get; set; }
        public string Autor     { get; set; }
        public string Zanr      { get; set; }
        public int    Godina    { get; set; }
        public double Ocena     { get; set; }

        public Knjiga(string naslov, string autor, string zanr, int godina, double ocena)
        {
            Naslov = naslov;
            Autor  = autor;
            Zanr   = zanr;
            Godina = godina;
            Ocena  = ocena;
        }

        
        public static List<Knjiga> UcitajIzFajla(string putanja)
        {
            var lista = new List<Knjiga>();
            if (!File.Exists(putanja)) return lista;

            foreach (var linija in File.ReadAllLines(putanja, System.Text.Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linija)) continue;

                
                int lastComma   = linija.LastIndexOf(',');
                int beforeLast  = linija.LastIndexOf(',', lastComma - 1);
                int beforeBefore = linija.LastIndexOf(',', beforeLast - 1);
                int firstComma  = linija.IndexOf(',');

                try
                {
                    double ocena  = double.Parse(linija.Substring(lastComma + 1).Trim(),
                                        CultureInfo.InvariantCulture);
                    int    godina = int.Parse(linija.Substring(beforeLast + 1,
                                        lastComma - beforeLast - 1).Trim());
                    string zanr   = linija.Substring(beforeBefore + 1,
                                        beforeLast - beforeBefore - 1).Trim();
                    string autor  = linija.Substring(firstComma + 1,
                                        beforeBefore - firstComma - 1).Trim();
                    string naslov = linija.Substring(0, firstComma).Trim();

                    lista.Add(new Knjiga(naslov, autor, zanr, godina, ocena));
                }
                catch {     }
            }
            return lista;
        }

       
        public static void SacuvajUFajl(string putanja, List<Knjiga> lista)
        {
            var linije = new List<string>();
            foreach (var k in lista)
                linije.Add(string.Format("{0},{1},{2},{3},{4}",
                    k.Naslov, k.Autor, k.Zanr, k.Godina,
                    k.Ocena.ToString(CultureInfo.InvariantCulture)));

            File.WriteAllLines(putanja, linije, System.Text.Encoding.UTF8);
        }

        public override string ToString() => $"{Naslov} — {Autor}";
    }
}
