using Assignment_2___Data_Access.Assignment2.Data;
using Assignment_2___Data_Access.Assignment2.Models;
using Assignment_2___Data_Access.Data;
using Assignment_2___Data_Access.Logic;
using Assignment_2___Data_Access.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment_2___Data_Access
{
    class Program
    {
        static void Main()
        {
            Console.Title = "SODV2202 - Assignment 2 (Ime Iquoho)";
            ConsoleColorizer.Info("Initializing application...");

            // ------------------------------
            // Load database
            // ------------------------------
            Database.Load();
            ConsoleColorizer.Success("Database loaded.");

            var loader = new CsvLoader();
            var table = new TableRenderer();

            List<Player> players = new List<Player>();

            try
            {
                players = loader.Load("players.csv");

                if (players.Count == 0)
                    ConsoleColorizer.Error("CSV loaded but contains no valid rows.");
                else
                    ConsoleColorizer.Success($"CSV Loaded Successfully. Total Records: {players.Count}");
            }
            catch (Exception ex)
            {
                ConsoleColorizer.Error("Error loading CSV: " + ex.Message);
            }

            // ------------------------------
            // MAIN MENU LOOP
            // ------------------------------
            while (true)
            {
                ConsoleColorizer.Warn("\n================ MENU ================");
                Console.WriteLine("1) Show all players");
                Console.WriteLine("2) Apply filter");
                Console.WriteLine("3) Apply sort");
                Console.WriteLine("4) Filter + Sort");
                Console.WriteLine("5) Preset Queries");
                Console.WriteLine("6) Exit");
                Console.WriteLine("7) Add New User");
                Console.WriteLine("8) View All Users");
                Console.WriteLine("9) View Query Logs");
                Console.WriteLine("10) View Saved Results");
                Console.Write("Choose: ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    // -----------------------------------
                    case "1":
                        table.Render(players);
                        break;

                    // -----------------------------------
                    case "2":
                        Console.Write("Enter filter: ");
                        string filter = Console.ReadLine() ?? "";

                        var filtered = FilterEngine.ApplyFilters(players, filter);

                        Database.AddLog($"Filter used: {filter}");
                        Database.AddResult(filtered);

                        table.Render(filtered);
                        break;

                    // -----------------------------------
                    case "3":
                        Console.Write("Enter sort (e.g., G desc): ");
                        string sort = Console.ReadLine() ?? "";

                        var sorted = SortEngine.ApplySort(players, sort);

                        Database.AddLog($"Sort used: {sort}");
                        Database.AddResult(sorted);

                        table.Render(sorted);
                        break;

                    // -----------------------------------
                    case "4":
                        Console.Write("Enter filter: ");
                        string f = Console.ReadLine() ?? "";

                        Console.Write("Enter sort: ");
                        string s = Console.ReadLine() ?? "";

                        var fdata = FilterEngine.ApplyFilters(players, f);
                        var sdata = SortEngine.ApplySort(fdata, s);

                        Database.AddLog($"Filter+Sort used: {f} | {s}");
                        Database.AddResult(sdata);

                        table.Render(sdata);
                        break;

                    // -----------------------------------
                    case "5":
                        ShowPresetQueries(players, table);
                        break;

                    // -----------------------------------
                    case "6":
                        ConsoleColorizer.Info("Saving database before exit...");
                        Database.Save();
                        ConsoleColorizer.Success("Goodbye!");
                        return;

                    // -----------------------------------
                    case "7":
                        AddNewUser();
                        break;

                    // -----------------------------------
                    case "8":
                        table.RenderUsers(Database.GetUsers());
                        break;

                    // -----------------------------------
                    case "9":
                        table.RenderLogs(Database.GetLogs());
                        break;

                    // -----------------------------------
                    case "10":
                        table.RenderResults(Database.GetResults());
                        break;

                    default:
                        ConsoleColorizer.Error("Invalid option. Try again.");
                        break;
                }
            }
        }

        // =========================================================
        // ADD NEW USER
        // =========================================================
        static void AddNewUser()
        {
            Console.Write("Enter user name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Enter age: ");
            int age = int.TryParse(Console.ReadLine(), out int a) ? a : 0;

            var user = new User
            {
                Name = name,
                Email = email,
                Age = age
            };

            Database.AddUser(user);
            ConsoleColorizer.Success("User added successfully!");
        }

        // =========================================================
        // PRESET QUERIES
        // =========================================================
        static void ShowPresetQueries(List<Player> players, TableRenderer table)
        {
            ConsoleColorizer.Warn("\n====== PRESET QUERIES ======");
            Console.WriteLine("1) Top 10 Goal Scorers");
            Console.WriteLine("2) Top 10 Assists");
            Console.WriteLine("3) Best Shooting Percentage");
            Console.WriteLine("4) GP > 50 AND P > 70");
            Console.WriteLine("5) Back");
            Console.Write("Choose: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    var topG = players.OrderByDescending(p => p.G).Take(10).ToList();
                    Database.AddLog("Preset: Top Goals");
                    Database.AddResult(topG);
                    table.Render(topG);
                    break;

                case "2":
                    var topA = players.OrderByDescending(p => p.A).Take(10).ToList();
                    Database.AddLog("Preset: Top Assists");
                    Database.AddResult(topA);
                    table.Render(topA);
                    break;

                case "3":
                    var topS = players.OrderByDescending(p => p.SPercentage).Take(10).ToList();
                    Database.AddLog("Preset: Shooting %");
                    Database.AddResult(topS);
                    table.Render(topS);
                    break;

                case "4":
                    var gpP = players.Where(p => p.GP > 50 && p.P > 70).ToList();
                    Database.AddLog("Preset: GP>50 & P>70");
                    Database.AddResult(gpP);
                    table.Render(gpP);
                    break;

                default:
                    ConsoleColorizer.Warn("Returning...");
                    break;
            }
        }
    }
}
