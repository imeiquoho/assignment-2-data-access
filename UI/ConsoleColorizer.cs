using System;

namespace Assignment_2___Data_Access.UI
{
    public static class ConsoleColorizer
    {
        // ============================================================
        // BASIC COLOR OUTPUT
        // ============================================================
        public static void Info(string msg)
        {
            Write(msg, ConsoleColor.Cyan);
        }

        public static void Success(string msg)
        {
            Write(msg, ConsoleColor.Green);
        }

        public static void Warn(string msg)
        {
            Write(msg, ConsoleColor.Yellow);
        }

        public static void Error(string msg)
        {
            Write(msg, ConsoleColor.Red);
        }

        public static void Neutral(string msg)
        {
            Console.ResetColor();
            Console.WriteLine(msg);
        }

        // ============================================================
        // TIMESTAMPED VARIANTS (Useful for logs)
        // ============================================================
        public static void InfoTS(string msg)
        {
            Write($"[{Timestamp()}] {msg}", ConsoleColor.Cyan);
        }

        public static void SuccessTS(string msg)
        {
            Write($"[{Timestamp()}] {msg}", ConsoleColor.Green);
        }

        public static void WarnTS(string msg)
        {
            Write($"[{Timestamp()}] {msg}", ConsoleColor.Yellow);
        }

        public static void ErrorTS(string msg)
        {
            Write($"[{Timestamp()}] {msg}", ConsoleColor.Red);
        }


        // ============================================================
        // INTERNAL: SAFE WRITER
        // ============================================================
        private static void Write(string msg, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ForegroundColor = old;
        }

        private static string Timestamp()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
