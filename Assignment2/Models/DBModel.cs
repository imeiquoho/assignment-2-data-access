using System.Collections.Generic;

namespace Assignment_2___Data_Access.Assignment2.Models
{
    public class DBModel
    {
        public List<User> Users { get; set; } = new();
        public List<string> SavedFilters { get; set; } = new();
        public List<string> SavedSorts { get; set; } = new();
        public List<string> QueryLogs { get; set; } = new();
        public List<List<Player>> SavedResults { get; set; } = new();
    }
}
