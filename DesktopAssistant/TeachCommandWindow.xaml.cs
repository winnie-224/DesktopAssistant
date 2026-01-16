using System.Globalization;
using System.Windows;

namespace DesktopAssistant
{
    public partial class TeachCommandWindow : Window
    {
        public TeachCommandWindow()
        {
            InitializeComponent();
        }
        public void Save_Click(object sender, RoutedEventArgs e)
        {
            string trigger = TriggerBox.Text.Trim().ToLower();
            string uri = UriBox.Text.Trim();
            string guidance = GuidanceBox.Text.Trim();

            //Field validation
            if (string.IsNullOrWhiteSpace(trigger) || string.IsNullOrWhiteSpace(uri) || string.IsNullOrWhiteSpace(guidance))
            {
                System.Windows.Forms.MessageBox.Show("All fields are mandatory.", "Invalid input");
                return;
            }
            if (!uri.StartsWith("ms-settings:", StringComparison.Ordinal))
            {
                System.Windows.Forms.MessageBox.Show("URI must start with ms-settings:", "Invalid URI");
                return;
            }
            //Load users commands only
            var commands = CommandStore.Load();
            bool exists = commands.Any(c => c.Trigger.Equals(trigger, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                System.Windows.Forms.MessageBox.Show("This command already exists.", "Duplicate command");
                return;
            }
            commands.Add(new AssistantCommand
            {
                Trigger = trigger,
                Uri = uri,
                Guidance = guidance
            });
            CommandStore.Save(commands);
            CommandResolver.Reload();

            DialogResult = true;
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
