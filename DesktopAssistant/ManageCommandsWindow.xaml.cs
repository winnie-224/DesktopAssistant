using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace DesktopAssistant
{
    public partial class ManageCommandsWindow : Window
    {
        private List<ManagedCommand> managedCommands;

        public ManageCommandsWindow()
        {
            InitializeComponent();

            managedCommands = CommandManagementService.LoadAll();
            CommandsGrid.ItemsSource = managedCommands;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Commit any in-progress edits
            CommandsGrid.CommitEdit();
            CommandsGrid.CommitEdit();

            // 1️⃣ Save USER commands only
            var userCommands = managedCommands
                .Where(c => c.Source == CommandSource.User)
                .Select(ToAssistantCommand)
                .ToList();

            CommandStore.Save(userCommands);

            // 2️⃣ Update PACK command enable/disable state
            CommandPackStore.UpdateEnabledStates(
                managedCommands.Where(c => c.Source == CommandSource.Pack));

            // 3️⃣ Reload runtime resolver
            CommandResolver.Reload();

            DialogResult = true;
            Close();
        }

        private AssistantCommand ToAssistantCommand(ManagedCommand managed)
        {
            return new AssistantCommand
            {
                Trigger = managed.Trigger,
                Uri = managed.Uri,
                Guidance = managed.Guidance,
                IsEnabled = managed.IsEnabled,
                Keywords = managed.KeywordsText
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(k => k.Trim())
                    .ToList()
            };
        }
    }
}
