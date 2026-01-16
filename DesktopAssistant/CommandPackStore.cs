using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DesktopAssistant
{
    static class CommandPackStore
    {
        private static readonly string PacksFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Knowledge", "packs");

        public static List<CommandPack> LoadAll()
        {
            Directory.CreateDirectory(PacksFolder);

            var packs = new List<CommandPack>();

            foreach (var file in Directory.GetFiles(PacksFolder, "*.json"))
            {
                try
                {
                    var json = File.ReadAllText(file);

                    var pack = JsonSerializer.Deserialize<CommandPack>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    if (pack != null && pack.Commands.Count > 0)
                    {
                        packs.Add(pack);
                    }
                }
                catch(Exception e)
                {
                    // ignore invalid pack files
                    File.AppendAllText("pack_errors.log", e.ToString());
                }
            }

            return packs;
        }

        public static void Import(string sourceFile)
        {
            Directory.CreateDirectory(PacksFolder);

            var fileName = Path.GetFileName(sourceFile);
            var destination = Path.Combine(PacksFolder, fileName);

            File.Copy(sourceFile, destination, overwrite: true);
        }
        public static void UpdateEnabledStates(IEnumerable<ManagedCommand> managedPackCommands)
        {
            Directory.CreateDirectory(PacksFolder);
            var enabledLookup = managedPackCommands
                .ToDictionary(c=>c.Trigger, c=>c.IsEnabled, StringComparer.OrdinalIgnoreCase);
            foreach(var file in Directory.GetFiles(PacksFolder, "*.json"))
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var pack = JsonSerializer.Deserialize<CommandPack>(
                        json, 
                        new JsonSerializerOptions {
                            PropertyNameCaseInsensitive = true
                        });
                    if (pack?.Commands == null)
                    {
                        continue;
                    }
                    bool modified = false;
                    foreach(var command in pack.Commands)
                    {
                        if(enabledLookup.TryGetValue(command.Trigger, out bool isEnabled))
                        {
                            if(command.IsEnabled != isEnabled)
                            {
                                command.IsEnabled = isEnabled;
                                modified = true;
                            }
                        }
                    }
                    if (modified)
                    {
                        var updatedJson = JsonSerializer.Serialize(
                            pack,
                            new JsonSerializerOptions
                            {
                                WriteIndented = true
                            });
                        File.WriteAllText(file, updatedJson);

                    }
                }
                catch
                {
                    //ignore invalid packs
                }
            }
        }
    }
}
