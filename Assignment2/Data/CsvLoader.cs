using Assignment_2___Data_Access.Assignment2.Models;
using Assignment_2___Data_Access.UI;
using System;
using System.Collections.Generic;
using System.IO;

namespace Assignment_2___Data_Access.Data
{
    public class CsvLoader
    {
        private const int ExpectedColumns = 21;

        public List<Player> Load(string path)
        {
            var players = new List<Player>();

            if (!File.Exists(path))
            {
                ConsoleColorizer.Error($"CSV file not found at path: {path}");
                return players;
            }

            var lines = File.ReadAllLines(path);

            if (lines.Length <= 1)
            {
                ConsoleColorizer.Error("CSV file contains no data rows.");
                return players;
            }

            // Loop through rows
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                {
                    ConsoleColorizer.Warn($"Skipping empty row {i}.");
                    continue;
                }

                var row = line.Split(',');

                // Validate column count
                if (row.Length != ExpectedColumns)
                {
                    ConsoleColorizer.Warn(
                        $"Skipping row {i}: Expected {ExpectedColumns} columns, found {row.Length}."
                    );
                    continue;
                }

                try
                {
                    Player p = ParsePlayer(row);
                    players.Add(p);
                }
                catch (Exception ex)
                {
                    ConsoleColorizer.Error($"Row {i} parse error: {ex.Message}");
                }
            }

            ConsoleColorizer.Success($"CSV Load Complete — {players.Count} valid player records imported.");
            return players;
        }

        private Player ParsePlayer(string[] r)
        {
            int ToInt(string s) => int.TryParse(s, out var v) ? v : 0;
            double ToDouble(string s) => double.TryParse(s, out var v) ? v : 0.0;

            return new Player
            {
                PlayerName = r[0].Trim(),
                Team = r[1].Trim(),
                Pos = r[2].Trim(),

                GP = ToInt(r[3]),
                G = ToInt(r[4]),
                A = ToInt(r[5]),
                P = ToInt(r[6]),
                PlusMinus = ToInt(r[7]),
                PIM = ToInt(r[8]),

                PperGP = ToDouble(r[9]),
                PPG = ToInt(r[10]),
                PPP = ToInt(r[11]),
                SHG = ToInt(r[12]),
                SHP = ToInt(r[13]),
                GWG = ToInt(r[14]),
                OTG = ToInt(r[15]),

                S = ToInt(r[16]),
                SPercentage = ToDouble(r[17]),
                TOIperGP = ToDouble(r[18]),
                ShiftsPerGP = ToInt(r[19]),
                FOWPercentage = ToDouble(r[20])
            };
        }
    }
}
