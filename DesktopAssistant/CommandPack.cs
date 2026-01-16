
namespace DesktopAssistant
{
    public class CommandPack
    {
        public string PackName { get; set; } = "";
        public string Version { get; set; } = "";
        public List<AssistantCommand> Commands { get; set; } = new();
    }
}
