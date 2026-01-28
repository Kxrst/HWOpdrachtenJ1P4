using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Programmeer_opdrachten_week_6;


namespace VluchtInfoSysteem
{
   
  
    class Program
    {
        static void Main(string[] args)
        {
            string bestand = "vluchtgegevens.txt";

            // 1. Inlezen records
            List<VluchtRecord> records = LeesVluchtRecords(bestand);

            // 2. Omzetten naar domeinobjecten
            List<Vlucht> vluchten = MaakVluchten(records);

            // 3. Tabel afdrukken
            PrintVluchten(vluchten);
        }

        static List<VluchtRecord> LeesVluchtRecords(string pad)
        {
            List<VluchtRecord> records = new List<VluchtRecord>();
            string[] regels = File.ReadAllLines(pad);

            foreach (string regel in regels)
            {
                if (string.IsNullOrWhiteSpace(regel) || regel.StartsWith("="))
                    continue;

                if (regel.StartsWith("VluchtNr"))
                    continue;

                string[] parts = regel.Split(',', StringSplitOptions.TrimEntries);

                if (parts.Length < 11)
                    continue;

                var record = new VluchtRecord
                {
                    VluchtNr = parts[0],
                    Maatschappij = parts[1].Replace("(", "").Replace(")", ""),
                    Van = parts[2],
                    Naar = parts[3],
                    Vertrek = parts[5],
                    Status = parts[6],
                    Optijd = parts[7],
                    Model = parts[9],
                    CallSign = parts[10],
                    Owner = parts.Length > 11 ? parts[11] : ""
                };

                records.Add(record);
            }

            return records;
        }

        static List<Vlucht> MaakVluchten(List<VluchtRecord> records)
        {
            List<Vlucht> vluchten = new List<Vlucht>();

            foreach (var rec in records)
            {
                try
                {
                    DateTime vertrek = DateTime.Parse(rec.Vertrek, new CultureInfo("nl-NL"));

                    Vliegtuig vliegtuig = new Vliegtuig(rec.Model, rec.CallSign, rec.VluchtNr);
                    Bestemming van = new Bestemming(rec.Van, "");
                    Bestemming naar = new Bestemming(rec.Naar, "");

                    Maatschappij maatschappij = new Maatschappij(rec.Maatschappij, rec.VluchtNr.Substring(0, 2));
                    Uitvoerder uitvoerder = new Uitvoerder(rec.VluchtNr, maatschappij);
                    List<Uitvoerder> uitvoerders = new List<Uitvoerder> { uitvoerder };

                    Vlucht vlucht = new Vlucht(vliegtuig, van, naar, vertrek, rec.Status, uitvoerders);
                    vluchten.Add(vlucht);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fout bij verwerken van record {rec.VluchtNr}: {ex.Message}");
                }
            }

            return vluchten;
        }

        static void PrintVluchten(List<Vlucht> vluchten)
        {
            Console.WriteLine("{0,-10} {1,-20} {2,-10} {3,-25} {4,-15}",
                "Schema", "Herkomst", "Vluchtnr.", "Maatschappij", "Opmerkingen");
            Console.WriteLine(new string('-', 85));

            foreach (var vlucht in vluchten)
            {
                string tijd = vlucht.Vertrek.ToString("HH:mm");
                string herkomst = vlucht.Van.Naam;
                string vluchtnr = vlucht.Vliegtuig.VluchtNr;
                string maatschappij = vlucht.Uitvoerders.First().Maatschappij.Naam;
                string opmerkingen = vlucht.Status;

                Console.WriteLine("{0,-10} {1,-20} {2,-10} {3,-25} {4,-15}",
                    tijd, herkomst, vluchtnr, maatschappij, opmerkingen);
            }
        }
    }
}
