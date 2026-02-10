namespace QuickMath
{
    public class HistoryManager
    {
        private readonly string historyFile = "calculation_history.txt";
        private List<string> history = new List<string>();

        public void AddToHistory(string calculation)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {calculation}";
            history.Add(entry);
            SaveHistory();
        }

        private void SaveHistory()
        {
            try
            {
                File.AppendAllText(historyFile, history[history.Count - 1] + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving history: {ex.Message}");
            }
        }

        public void ShowHistory()
        {
            if (!File.Exists(historyFile))
            {
                Console.WriteLine("No history found.");
                return;
            }

            Console.WriteLine("\n=== Calculation History ===");
            string[] lines = File.ReadAllLines(historyFile);

            if (lines.Length == 0)
            {
                Console.WriteLine("No calculations yet.");
                return;
            }

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
            Console.WriteLine("===========================\n");
        }

        public void ClearHistory()
        {
            if (File.Exists(historyFile))
            {
                File.Delete(historyFile);
                history.Clear();
                Console.WriteLine("History cleared!");
            }
        }
    }
}