using Assignment_2___Data_Access.Assignment2.Models;
using Assignment_2___Data_Access.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Assignment_2___Data_Access.Logic
{
    public static class SortEngine
    {
        public static List<Player> ApplySort(List<Player> data, string? sortExpression)
        {
            if (string.IsNullOrWhiteSpace(sortExpression))
            {
                ConsoleColorizer.Warn("No sort expression provided — returning original dataset.");
                return data;
            }

            var sortFields = sortExpression
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();

            if (sortFields.Count == 0)
            {
                ConsoleColorizer.Warn("Sort expression was empty. Returning original dataset.");
                return data;
            }

            IOrderedEnumerable<Player>? ordered = null;

            for (int i = 0; i < sortFields.Count; i++)
            {
                string expr = sortFields[i];

                // Expected format: "G desc" or "A asc"
                var parts = expr.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string field = parts[0];
                bool desc = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

                PropertyInfo? prop = typeof(Player).GetProperty(field);

                if (prop == null)
                {
                    ConsoleColorizer.Error($"Sort Error → Field '{field}' does not exist. Skipping this key.");
                    continue;
                }

                ConsoleColorizer.Info($"Applying sort key → {field} {(desc ? "DESC" : "ASC")}");

                // KEY SELECTOR — FIXES: null values + string sorting
                Func<Player, object> keySelector = p =>
                {
                    try
                    {
                        object? raw = prop.GetValue(p);

                        if (raw == null)
                            return -999999; // put nulls at bottom

                        // Convert numbers to double for stable sorting
                        if (double.TryParse(raw.ToString(), out double numeric))
                            return numeric;

                        return raw.ToString() ?? "";
                    }
                    catch
                    {
                        return -999999;
                    }
                };

                // FIRST KEY
                if (ordered == null)
                {
                    ordered = desc
                        ? data.OrderByDescending(keySelector)
                        : data.OrderBy(keySelector);
                }
                else
                {
                    // ADDITIONAL KEYS
                    ordered = desc
                        ? ordered.ThenByDescending(keySelector)
                        : ordered.ThenBy(keySelector);
                }
            }

            if (ordered == null)
            {
                ConsoleColorizer.Warn("No valid sort keys were applied — returning original list.");
                return data;
            }

            ConsoleColorizer.Success("Sorting complete.");
            return ordered.ToList();
        }
    }
}
