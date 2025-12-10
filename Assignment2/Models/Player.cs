namespace Assignment_2___Data_Access.Assignment2.Models
{
    public class Player
    {
        // ============================
        // TEXT FIELDS
        // ============================
        public string? PlayerName { get; set; } = string.Empty;
        public string? Team { get; set; } = string.Empty;
        public string? Pos { get; set; } = string.Empty;

        // ============================
        // NUMERIC FIELDS
        // ============================
        public int GP { get; set; } = 0;
        public int G { get; set; } = 0;
        public int A { get; set; } = 0;
        public int P { get; set; } = 0;
        public int PlusMinus { get; set; } = 0;
        public int PIM { get; set; } = 0;

        public double PperGP { get; set; } = 0.0;
        public int PPG { get; set; } = 0;
        public int PPP { get; set; } = 0;
        public int SHG { get; set; } = 0;
        public int SHP { get; set; } = 0;
        public int GWG { get; set; } = 0;
        public int OTG { get; set; } = 0;

        public int S { get; set; } = 0;
        public double SPercentage { get; set; } = 0.0;

        public double TOIperGP { get; set; } = 0.0;
        public int ShiftsPerGP { get; set; } = 0;
        public double FOWPercentage { get; set; } = 0.0;
    }
}
