using Assignment_2___Data_Access.Assignment2.Models;
using System;
using System.Collections.Generic;

namespace Assignment_2___Data_Access.UI
{
    public class TableRenderer
    {
        // ============================================================
        // RENDER PLAYER TABLE
        // ============================================================
        public void Render(List<Player> data)
        {
            if (data == null || data.Count == 0)
            {
                ConsoleColorizer.Error("No player data to display.");
                return;
            }

            ConsoleColorizer.Info("\n==================== PLAYER LIST ====================");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(
                $"{"Name",-20} {"Team",-5} {"Pos",-4} " +
                $"{"GP",4} {"G",4} {"A",4} {"P",4} " +
                $"{"+/-",5} {"PIM",5} {"S%",6} {"FOW%",7}"
            );
            Console.ResetColor();

            ConsoleColorizer.Warn(new string('-', 90));

            foreach (var p in data)
            {
                if (p == null) continue;

                // Row highlighting rules
                if (p.P >= 75)
                    Console.ForegroundColor = ConsoleColor.Green;
                else if (p.G >= 40)
                    Console.ForegroundColor = ConsoleColor.Magenta;
                else if (p.P < 20 && p.GP > 40)
                    Console.ForegroundColor = ConsoleColor.Red;
                else
                    Console.ResetColor();

                Console.WriteLine(
                    $"{p.PlayerName,-20} {p.Team,-5} {p.Pos,-4} " +
                    $"{p.GP,4} {p.G,4} {p.A,4} {p.P,4} " +
                    $"{p.PlusMinus,5} {p.PIM,5} " +
                    $"{p.SPercentage,6:N1} {p.FOWPercentage,7:N1}"
                );

                Console.ResetColor();
            }

            ConsoleColorizer.Warn(new string('-', 90));
        }


        // ============================================================
        // RENDER USERS TABLE
        // ============================================================
        public void RenderUsers(List<User> users)
        {
            if (users == null || users.Count == 0)
            {
                ConsoleColorizer.Error("No users found in the database.");
                return;
            }

            ConsoleColorizer.Info("\n==================== USERS ====================");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{"Name",-20} {"Email",-30} {"Age",5}");
            Console.ResetColor();

            ConsoleColorizer.Warn(new string('-', 60));

            foreach (var u in users)
            {
                Console.WriteLine($"{u.Name,-20} {u.Email,-30} {u.Age,5}");
            }

            ConsoleColorizer.Warn(new string('-', 60));
        }


        // ============================================================
        // RENDER LOGS TABLE
        // ============================================================
        public void RenderLogs(List<string> logs)
        {
            if (logs == null || logs.Count == 0)
            {
                ConsoleColorizer.Error("No logs recorded yet.");
                return;
            }

            ConsoleColorizer.Info("\n==================== QUERY LOGS ====================");

            int i = 1;
            foreach (var log in logs)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"[{i}] ");
                Console.ResetColor();
                Console.WriteLine(log);
                i++;
            }

            ConsoleColorizer.Warn(new string('-', 50));
        }


        // ============================================================
        // RENDER SAVED RESULTS (LIST OF PLAYER LISTS)
        // ============================================================
        public void RenderResults(List<List<Player>> results)
        {
            if (results == null || results.Count == 0)
            {
                ConsoleColorizer.Error("No saved results available.");
                return;
            }

            ConsoleColorizer.Info("\n==================== SAVED RESULTS ====================");

            int index = 1;

            foreach (var resultSet in results)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nResult #{index}  —  {resultSet.Count} Players");
                Console.ResetColor();

                ConsoleColorizer.Warn(new string('-', 60));

                Render(resultSet); // reuse player table renderer

                index++;
            }

            ConsoleColorizer.Warn(new string('-', 60));
        }
    }
}
