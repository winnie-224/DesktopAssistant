namespace DesktopAssistant
{
    static class CommandManagementService
    {
        public static List<ManagedCommand> LoadAll()
        {
            var result = new List<ManagedCommand>();
            //Built-in
            foreach(var command in DefaultCommands.Get())
            {
                result.Add(ToManaged(command, CommandSource.BuiltIn));
            }
            //Packs
            foreach(var pack in CommandPackStore.LoadAll())
            {
                foreach(var command in pack.Commands)
                {
                    result.Add(ToManaged(command, CommandSource.Pack));
                }
            }
            //User
            foreach(var command in CommandStore.Load())
            {
                result.Add(ToManaged(command, CommandSource.User));
            }
            return result;
        }

        private static ManagedCommand ToManaged(AssistantCommand command, CommandSource source)
        {
            return new ManagedCommand
            {
                Trigger = command.Trigger,
                Uri = command.Uri,
                Guidance = command.Guidance,
                IsEnabled = command.IsEnabled,
                KeywordsText = string.Join(", ", command.Keywords ?? new()),
                Source = source
            };
        }
    }
}
