namespace DesktopAssistant
{
    public enum CommandSource
    {
        BuiltIn,
        User,
        Pack
    }
    public class ManagedCommand
    {
        public string Trigger { get; set; } = "";
        public string Uri { get; set; } = "";
        public string Guidance { get; set; } = "";
        public bool IsEnabled { get; set; }
        public string KeywordsText { get; set; } = "";
        public CommandSource Source { get; set; }

        public bool CanEdit => Source == CommandSource.User;
        public bool CanToggle => Source != CommandSource.BuiltIn;
    }
}
