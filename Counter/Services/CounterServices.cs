using Counter.Models;

namespace Counter.Services
{
    public class CounterService
    {
        private string filePath = Path.Combine(FileSystem.AppDataDirectory, "counters.txt");

        public void SaveCounters(List<CounterModel> counters)
        {
            try
            {
                List<string> lines = new List<string>();

                foreach (var counter in counters)
                {
                    lines.Add($"{counter.Name}|{counter.Value}");
                }

                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd zapisu: {ex.Message}");
            }
        }

        public List<CounterModel> LoadCounters()
        {
            List<CounterModel> counters = new List<CounterModel>();

            try
            {
                if (!File.Exists(filePath))
                    return counters;

                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2)
                    {
                        string name = parts[0];
                        int value = int.Parse(parts[1]);
                        counters.Add(new CounterModel(name) { Value = value });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd odczytu: {ex.Message}");
            }

            return counters;
        }
    }
}