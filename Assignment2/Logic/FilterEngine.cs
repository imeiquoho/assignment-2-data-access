using Assignment_2___Data_Access.Assignment2.Models;
using Assignment_2___Data_Access.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Assignment_2___Data_Access.Logic
{
    public static class FilterEngine
    {
        private static readonly string[] Operators = { ">=", "<=", "==", ">", "<" };

        // ============================
        // PUBLIC ENTRY POINT
        // ============================
        public static List<Player> ApplyFilters(List<Player> data, string? filterExpression)
        {
            if (string.IsNullOrWhiteSpace(filterExpression))
            {
                ConsoleColorizer.Warn("No filter expression provided — returning original dataset.");
                return data;
            }

            // Support OR logic: G > 20 || A > 30
            if (filterExpression.Contains("||"))
                return HandleOrExpression(data, filterExpression);

            // Default AND logic
            return HandleAndExpression(data, filterExpression);
        }

        // ============================
        // OR LOGIC (expr1 || expr2)
        // ============================
        private static List<Player> HandleOrExpression(List<Player> data, string expr)
        {
            var parts = expr.Split("||", StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => x.Trim())
                            .ToList();

            ConsoleColorizer.Info($"Detected OR expression: {expr}");

            var result = new HashSet<Player>();

            foreach (var part in parts)
            {
                foreach (var p in HandleAndExpression(data, part))
                    result.Add(p);
            }

            ConsoleColorizer.Success($"OR filtering complete → {result.Count} results.");
            return result.ToList();
        }

        // ============================
        // AND LOGIC (expr1 && expr2)
        // ============================
        private static List<Player> HandleAndExpression(List<Player> data, string expr)
        {
            var filters = expr.Replace("&&", ",")
                              .Split(',')
                              .Select(f => f.Trim())
                              .Where(f => !string.IsNullOrWhiteSpace(f))
                              .ToList();

            foreach (var filter in filters)
                data = ApplySingleFilter(data, filter);

            ConsoleColorizer.Success($"AND filtering complete → {data.Count} results.");
            return data;
        }

        // ============================
        // APPLY SINGLE CONDITION
        // ============================
        private static List<Player> ApplySingleFilter(List<Player> data, string expr)
        {
            string? op = Operators.FirstOrDefault(expr.Contains);

            if (op == null)
            {
                ConsoleColorizer.Error($"Filter Error → Invalid expression: [{expr}]");
                return data;
            }

            var parts = expr.Split(op);

            if (parts.Length != 2)
            {
                ConsoleColorizer.Error($"Filter Error → Incorrect format: [{expr}]");
                return data;
            }

            string field = parts[0].Trim();
            string value = parts[1].Trim();

            PropertyInfo? prop = typeof(Player).GetProperty(field);

            if (prop == null)
            {
                ConsoleColorizer.Error($"Filter Error → Field '{field}' does not exist.");
                return data;
            }

            ConsoleColorizer.Info($"Applying filter: {field} {op} {value}");

            return data.Where(p =>
                p != null && Evaluate(p, prop, op, value)
            ).ToList();
        }

        // ============================
        // EVALUATE CONDITION
        // ============================
        private static bool Evaluate(Player p, PropertyInfo property, string op, string value)
        {
            object? raw = property.GetValue(p);

            if (raw == null)
                return false;

            string rawString = raw.ToString() ?? "";

            // ============================================
            // STRING FIELDS → PlayerName, Team, Pos
            // ============================================
            if (!double.TryParse(rawString, out double leftNum))
            {
                string left = rawString.ToLower();
                string right = value.ToLower();

                if (op == "==")
                    return left == right;

                ConsoleColorizer.Warn($"Warning: '{property.Name}' is a text field. Using Contains().");
                return left.Contains(right);
            }

            // ============================================
            // NUMERIC FIELDS
            // ============================================
            if (!double.TryParse(value, out double rightNum))
            {
                ConsoleColorizer.Error($"Invalid numeric value '{value}' for field '{property.Name}'.");
                return false;
            }

            return op switch
            {
                ">=" => leftNum >= rightNum,
                "<=" => leftNum <= rightNum,
                ">" => leftNum > rightNum,
                "<" => leftNum < rightNum,
                "==" => Math.Abs(leftNum - rightNum) < 0.00001,
                _ => false
            };
        }
    }
}
