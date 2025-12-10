using Assignment_2___Data_Access.Assignment2.Models;
using Assignment_2___Data_Access.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Assignment_2___Data_Access.Assignment2.Data
{
    public static class Database
    {
        private const string DbFile = "database.json";

        // ================================
        // IN-MEMORY STORAGE
        // ================================
        private static List<User> _users = new List<User>();
        private static List<string> _logs = new List<string>();
        private static List<List<Player>> _savedResults = new List<List<Player>>();

        // Public getters for Program.cs
        public static List<User> GetUsers() => _users;
        public static List<string> GetLogs() => _logs;
        public static List<List<Player>> GetResults() => _savedResults;

        // ================================
        // DATABASE MODEL FOR JSON
        // ================================
        private class DatabaseModel
        {
            public List<User>? Users { get; set; }
            public List<string>? Logs { get; set; }
            public List<List<Player>>? SavedResults { get; set; }
        }

        // ================================
        // LOAD DATABASE
        // ================================
        public static void Load()
        {
            if (!File.Exists(DbFile))
            {
                Save();     // create empty JSON file
                return;
            }

            try
            {
                string json = File.ReadAllText(DbFile);
                var model = JsonSerializer.Deserialize<DatabaseModel>(json);

                _users = model?.Users ?? new List<User>();
                _logs = model?.Logs ?? new List<string>();
                _savedResults = model?.SavedResults ?? new List<List<Player>>();

                ConsoleColorizer.Success("Database loaded.");
            }
            catch (Exception ex)
            {
                ConsoleColorizer.Error($"Database Load Error: {ex.Message}");
            }
        }

        // ================================
        // SAVE DATABASE
        // ================================
        public static void Save()
        {
            try
            {
                var model = new DatabaseModel
                {
                    Users = _users,
                    Logs = _logs,
                    SavedResults = _savedResults
                };

                string json = JsonSerializer.Serialize(model, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(DbFile, json);
            }
            catch (Exception ex)
            {
                ConsoleColorizer.Error($"Database Save Error: {ex.Message}");
            }
        }

        // ================================
        // ADD USER
        // ================================
        public static void AddUser(User user)
        {
            _users.Add(user);
            AddLog($"User added: {user.Name} ({user.Email})");
            Save();
        }

        // ================================
        // ADD LOG ENTRY
        // ================================
        public static void AddLog(string message)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            _logs.Add(entry);
            Save();
        }

        // ================================
        // ADD SAVED RESULT (LIST OF PLAYERS)
        // ================================
        public static void AddResult(List<Player> result)
        {
            if (result == null)
                return;

            _savedResults.Add(result);
            AddLog($"Saved result set ({result.Count} players)");
            Save();
        }
    }
}
