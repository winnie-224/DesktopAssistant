namespace DesktopAssistant
{
    static class DefaultCommands
    {
        public static List<AssistantCommand> Get()
        {
            return new List<AssistantCommand>
            {
                new AssistantCommand
                {
                    Trigger = "uninstall apps",
                    Uri = "ms-settings:appsfeatures",
                    Guidance =
                        "Select an app from the list, click the three dots, then choose Uninstall.",
                    Keywords = new List<string>
                    {
                        "remove application",
                        "remove",
                        "delete",
                        "uninstall"
                    }
                },
                new AssistantCommand
                {
                    Trigger = "change wallpaper",
                    Uri = "ms-settings:personalization-background",
                    Guidance =
                        "Choose a picture or slideshow for your desktop background.",
                    Keywords = new List<string>
                    {
                        "background",
                        "wallpaper",
                        "desktop image",
                        "theme background"
                    }
                },
                new AssistantCommand
                {
                    Trigger = "sleep timer",
                    Uri = "ms-settings:powersleep",
                    Guidance =
                        "Adjust screen and sleep timings under Power & Battery.",
                    Keywords = new List<string>
                    {
                        "sleep",
                        "screen off",
                        "timeout",
                        "power",
                        "battery"
                    }
                },
                new AssistantCommand
                {
                    Trigger = "bluetooth",
                    Uri = "ms-settings:bluetooth",
                    Guidance ="Turn Bluetooth on or off and manage connected devices.",
                    Keywords = new List<string>
                    {
                        "blue",
                        "wireless"
                    }
                },
                new AssistantCommand
                {
                    Trigger = "dark mode",
                    Uri = "ms-settings:personalization-colors",
                    Guidance ="Choose Dark mode under Choose your mode.",
                    Keywords = new List<string>
                    {
                        "night",
                        "night mode"
                    }
                }
            };
        }
    }
}
