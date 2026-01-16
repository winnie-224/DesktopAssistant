using System.IO;
using System.Text.Json;

namespace DesktopAssistant
{
    static class CommandStore
    {
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Knowledge", "user_commands.json");
        public static List<AssistantCommand> Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<AssistantCommand>();
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<AssistantCommand>>(json) ?? new List<AssistantCommand>();
            }
            catch
            {
                return new List<AssistantCommand>();
            }

        }
        public static void Save(List<AssistantCommand> commands)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            var json = JsonSerializer.Serialize(commands,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            File.WriteAllText(FilePath, json);
        }
    }
}
