using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Forms;



namespace DesktopAssistant
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Assistant assistant;
        private Storyboard? idleStoryBoard;
        private System.Windows.Forms.NotifyIcon? trayIcon;
        
        //UI cache of command triggers
        private List<string> allCommands = new();

        public MainWindow()
        {
            InitializeComponent();
            assistant = new Assistant
            {
                Name = "Assistant",
                Personality = LoadSavedPersonality()

            };

            AssistantImage.Source = PersonalityEngine.GetImage(assistant.Personality);
            SpeechBubble.Background = PersonalityEngine.GetAccentBrush(assistant.Personality);
            MessageText.Text = assistant.Speak("Hi! I can help you change windows settings.");

            ReloadCommands();
            LoadCommandBrowser();

            Loaded += (_, __) =>
            {
                StartIdleAnimation();
                InitializeTrayIcon();
            };

        }
        //Window behaviour
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            //Minimise assistant to tray
            e.Cancel = true;
            Hide();
        }
        //Assistant behaviour
        private void Assistant_Clicked(object sender, MouseButtonEventArgs e)
        {
            //StopIdleAnimation();
            PlayBounceAnimation();
            if (CommandBrowser.Visibility == Visibility.Visible)
            {
                CommandBrowser.Visibility = Visibility.Collapsed;
            }
            else
            {
                //LoadCommandBrowser();
                CommandBrowser.Visibility = Visibility.Visible;
            }
            MessageText.Text = assistant.SpeakIdle();
            //CommandInput.Focus();
            //StartIdleAnimation();
        }
        //Assistant command handling
        private void CommandInput_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                HandleUserCommand(CommandInput.Text);
                CommandInput.Clear();
            }
        }
        private void HandleUserCommand(string userCommand)
        {
            if (string.IsNullOrWhiteSpace(userCommand))
            {
                MessageText.Text = assistant.Speak("Type a command.");
                return;
            }
            var target = CommandResolver.Resolve(userCommand);
            if (target == null)
            {
                MessageText.Text = "I can help with: " + string.Join(", ", allCommands);
                return;
            }
            MessageText.Text = assistant.Speak(target.Guidance);
            WindowsSettingsLauncher.Open(target.Uri);

        }
        //Suggestions
        private void ReloadCommands()
        {
            allCommands = CommandResolver.GetAllTriggers();
            LoadSuggestions();
        }
        private void LoadSuggestions()
        {
            SuggestionsPanel.Children.Clear();
            foreach (var command in allCommands)
            {
                AddSuggestion(command);
            }
        }
        private void AddSuggestion(string suggestion)
        {
            var button = new System.Windows.Controls.Button
            {
                Content = suggestion,
                Margin = new Thickness(5),
                Padding = new Thickness(10, 4, 10, 4),
                FontSize = 12
            };
            button.Click += (_, __) =>
            {
                CommandInput.Text = suggestion;
                HandleUserCommand(suggestion);
                SuggestionsContainer.Visibility = Visibility.Collapsed;

            };
            SuggestionsPanel.Children.Add(button);
        }
        private void CommandInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            string command = CommandInput.Text.Trim().ToLower();

            SuggestionsPanel.Children.Clear();

            if (string.IsNullOrWhiteSpace(command))
            {
                SuggestionsContainer.Visibility = Visibility.Collapsed;
                return;
            }

            var matches = CommandResolver.GetSuggestions(command);
            if (matches.Count == 0)
            {
                SuggestionsContainer.Visibility = Visibility.Collapsed;
                return;
            }

            foreach (var match in matches)
            {
                AddSuggestion(match);
            }

            SuggestionsContainer.Visibility = Visibility.Visible;
        }


        //Assistant personality
        private void ChangePersonality(AssistantPersonality personality)
        {
            assistant.Personality = personality;
            Properties.Settings.Default.Personality = personality.ToString();
            Properties.Settings.Default.Save();
            AssistantImage.Source = PersonalityEngine.GetImage(personality);
            SpeechBubble.Background = PersonalityEngine.GetAccentBrush(personality);
            MessageText.Text = assistant.Speak($"Hi! I am {personality}.");
        }
        private AssistantPersonality LoadSavedPersonality()
        {
            return Enum.TryParse(Properties.Settings.Default.Personality, out AssistantPersonality p) ? p : AssistantPersonality.K;
        }
        private void MinimalPersonality_Click(object sender, RoutedEventArgs e) => ChangePersonality(AssistantPersonality.K);
        private void FormalPersonality_Click(object sender, RoutedEventArgs e) => ChangePersonality(AssistantPersonality.V);
        private void FriendlyPersonality_Click(object sender, RoutedEventArgs e) => ChangePersonality(AssistantPersonality.W);
        //Idle Animation
        private void StartIdleAnimation()
        {
            StopIdleAnimation();
            var duration = TimeSpan.FromSeconds(3);
            var scale = new DoubleAnimation
            {
                From = 1.0,
                To = 1.8,
                Duration = duration,
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };
            idleStoryBoard = new Storyboard();

            Storyboard.SetTarget(scale, AssistantImage);
            Storyboard.SetTargetProperty(scale, new PropertyPath("RenderTransform.ScaleX"));

            var scaleY = scale.Clone();
            Storyboard.SetTarget(scaleY, AssistantImage);
            Storyboard.SetTargetProperty(scaleY, new PropertyPath("RenderTransform.ScaleY"));

            idleStoryBoard.Children.Add(scale);
            idleStoryBoard.Children.Add(scaleY);
            idleStoryBoard.Begin();
        }
        private void StopIdleAnimation()
        {
            idleStoryBoard?.Stop();
            idleStoryBoard = null;
        }
        //Tray Icon
        private void InitializeTrayIcon()
        {
            trayIcon = new System.Windows.Forms.NotifyIcon
            {
                Icon = System.Drawing.SystemIcons.Application,
                Visible = true,
                Text = "Desktop Assistant"
            };
            trayIcon.DoubleClick += (_, __) => ToggleWindowVisibility();
            trayIcon.ContextMenuStrip = BuildTrayMenu();
        }
        private System.Windows.Forms.ContextMenuStrip BuildTrayMenu()
        {
            var menu = new System.Windows.Forms.ContextMenuStrip();
            var showHide = new System.Windows.Forms.ToolStripMenuItem("Show/Hide");
            showHide.Click += (_, __) => ToggleWindowVisibility();
            var teach = new System.Windows.Forms.ToolStripMenuItem("Teach me a new command?");
            teach.Click += (_, __) =>
            {
                var w = new TeachCommandWindow { Owner = this };
                if (w.ShowDialog() == true)
                {
                    ReloadCommands();
                    LoadCommandBrowser();
                    MessageText.Text = assistant.Speak("I've learned something new!");
                }
            };

            var manage = new System.Windows.Forms.ToolStripMenuItem("Manage learned commands");
            manage.Click += (_, __) =>
            {
                var w = new ManageCommandsWindow { Owner = this };
                if (w.ShowDialog() == true)
                {
                    ReloadCommands();
                    MessageText.Text = assistant.Speak("Commands updated.");
                }
            };

            var importPack = new ToolStripMenuItem("Import command pack");
            importPack.Click += (_, __) =>
            {
                using var dialog = new OpenFileDialog
                {
                    Filter = "Command Packs (*.json)|*.json",
                    Title = "Import Command Pack"
                };
                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    CommandPackStore.Import(dialog.FileName);
                    CommandResolver.Reload();
                    ReloadCommands();
                    LoadCommandBrowser();
                    MessageText.Text = assistant.Speak("I've learned a new set of commands!");
                }
            };

            var exit = new System.Windows.Forms.ToolStripMenuItem("Exit");
            exit.Click += (_, __) => ExitApplication();

            menu.Items.Add(showHide);
            menu.Items.Add(teach);
            menu.Items.Add(manage);
            menu.Items.Add(importPack);

            menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
            menu.Items.Add(exit);

            return menu;
        }
        private void ToggleWindowVisibility()
        {
            if (IsVisible)
            {
                Hide();
            }
            else
            {
                Show();
                Activate();
            }
        }

        private void ExitApplication()
        {
            trayIcon?.Dispose();
            trayIcon = null;
            System.Windows.Application.Current.Shutdown();
        }

        private void LoadCommandBrowser()
        {
            CommandListPanel.Children.Clear();
            foreach (var command in allCommands)
            {
                var button = new System.Windows.Controls.Button
                {
                    Content = command,
                    Margin = new Thickness(4),
                    Padding = new Thickness(8, 4, 8, 4),
                    FontSize = 12,
                };
                button.Click += (_, __) =>
                {
                    HandleUserCommand(command);
                    CommandBrowser.Visibility = Visibility.Collapsed;
                };
                CommandListPanel.Children.Add(button);
            }
        }
        private void PlayBounceAnimation()
        {
            StopIdleAnimation();
            var bounce = new Storyboard();

            //Squash down
            var squash = new DoubleAnimation
            {
                To = 0.88,
                Duration = TimeSpan.FromMilliseconds(90),
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            // Stretch (up)
            var stretch = new DoubleAnimation
            {
                To = 1.08,
                Duration = TimeSpan.FromMilliseconds(140),
                BeginTime = TimeSpan.FromMilliseconds(90),
                EasingFunction = new BackEase
                {
                    Amplitude = 0.4,
                    EasingMode = EasingMode.EaseOut
                }
            };

            // Settle back to normal
            var settle = new DoubleAnimation
            {
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(120),
                BeginTime = TimeSpan.FromMilliseconds(230),
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };
            foreach (var animation in new[] { squash, stretch, settle })
            {
                Storyboard.SetTarget(animation, AssistantScale);
                Storyboard.SetTargetProperty(
                    animation,
                    new PropertyPath(ScaleTransform.ScaleXProperty));
                bounce.Children.Add(animation);
                var y = animation.Clone();
                Storyboard.SetTarget(y, AssistantScale);
                Storyboard.SetTargetProperty(
                    y,
                    new PropertyPath(ScaleTransform.ScaleYProperty));
                bounce.Children.Add(y);
            }
            bounce.Completed += (_, __) => StartIdleAnimation();
            bounce.Begin();
        }
    }
}