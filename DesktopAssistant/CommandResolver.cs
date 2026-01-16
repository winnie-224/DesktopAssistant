using System;
using System.Collections.Generic;
using System.Linq;
namespace DesktopAssistant
{
    static class CommandResolver
    {
        private static readonly List<AssistantCommand> allCommands = new();
        static CommandResolver()
        {
            Reload();
        }
        public static void Reload()
        {
            allCommands.Clear();
            //Load built-in commands
            allCommands.AddRange(DefaultCommands.Get());
            //Load imported command packs
            var packs = CommandPackStore.LoadAll();

            foreach(var pack in packs)
            {
                foreach(var command in pack.Commands.Where(c=>c.IsEnabled))
                {
                    command.Keywords ??= new List<string>();
                    bool conflict = allCommands.Any(existing =>
                        existing.Trigger.Equals(
                            command.Trigger,
                            StringComparison.OrdinalIgnoreCase));
                    if (!conflict)
                    {
                        allCommands.Add(command);
                    }
                }
            }
            //Load user-taught commands
            var userCommands = CommandStore.Load();
            foreach(var command in userCommands.Where(c=>c.IsEnabled))
            {
                command.Keywords ??= new List<string>();
                bool conflict = allCommands.Any(existing =>
                existing.Trigger.Equals(
                    command.Trigger,
                    StringComparison.OrdinalIgnoreCase
                    ));
                if (!conflict)
                {
                    allCommands.Add(command);
                }
            }
        }
        public static AssistantCommand? Resolve(string inputCommand)
        {
            if (string.IsNullOrWhiteSpace(inputCommand)) return null;
            inputCommand = inputCommand.Trim().ToLower();
            foreach(var command in allCommands)
            {
                //Trigger match
                if (inputCommand.Contains(command.Trigger.ToLower())) return command;
                //Keyword match
                if(command.Keywords != null)
                {
                    foreach (var keyword in command.Keywords)
                    {
                        if (inputCommand.Contains(keyword.ToLower())) return command;
                    }
                }
            }
            return null;
        }
        public static List<string> GetAllTriggers()
        {
            return allCommands
                .Select(c => c.Trigger)
                .Distinct()
                .OrderBy(t => t)
                .ToList();

        }
        public static List<string> GetSuggestions(string inputCommand)
        {
            if (string.IsNullOrWhiteSpace(inputCommand)) return GetAllTriggers();
            inputCommand = inputCommand.Trim().ToLower();
            var results = new HashSet<string>();
            foreach(var command in allCommands)
            {
                //Trigger match
                if (command.Trigger.ToLower().Contains(inputCommand))
                {
                    results.Add(command.Trigger);
                    continue;
                }
                //Keyword match
                if(command.Keywords != null)
                {
                    foreach (var keyword in command.Keywords)
                    {
                        if (keyword.ToLower().Contains(inputCommand))
                        {
                            results.Add(command.Trigger);
                            break;
                        }
                    }
                }
            }
            return results.OrderBy(r=>r).ToList();
        }
    }
}