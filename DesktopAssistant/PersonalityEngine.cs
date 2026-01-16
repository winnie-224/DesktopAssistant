using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DesktopAssistant
{
    class PersonalityEngine
    {
        public static string Format(AssistantPersonality personality, string baseMessage)
        {
            return personality switch
            {
                AssistantPersonality.K => baseMessage,
                AssistantPersonality.V => baseMessage,
                AssistantPersonality.W => baseMessage,
                _ => baseMessage
            };

        }
        public static BitmapImage GetImage(AssistantPersonality personality)
        {
            string path = personality switch
            {
                AssistantPersonality.K => "Assets/Personalities/K.png",
                AssistantPersonality.V => "Assets/Personalities/V.png",
                AssistantPersonality.W => "Assets/Personalities/W.png",
                _ => "Assets/Personalities/K.png"
            };
            return new BitmapImage(new Uri($"pack://application:,,,/{path}"));
        }
        public static System.Windows.Media.Brush GetAccentBrush(AssistantPersonality personality)
        {
            return personality switch
            {
                AssistantPersonality.K => new SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 180, 200)),
                AssistantPersonality.V => new SolidColorBrush(System.Windows.Media.Color.FromRgb(90, 80, 160)),
                AssistantPersonality.W => new SolidColorBrush(System.Windows.Media.Color.FromRgb(70, 170, 255)),
                _ => System.Windows.Media.Brushes.LightBlue
            };
        }
        private static readonly Dictionary<AssistantPersonality, string[]> idleMessages = new()
        {
            {
                AssistantPersonality.K,
                new[]
                {
                    "Ready.",
                    "Awaiting command.",
                    "Standing by."
                }
            },
            {
                AssistantPersonality.V,
                new[]
                {
                    "How may I assist you?",
                    "Please let me know your request.",
                    "Standing by for instructions."
                }
            },
            {
                AssistantPersonality.W,
                new[]
                {
                    "Hi! What can I help you with? 😊",
                    "Need help with settings?",
                    "I’m right here!"
                }
            }
        };

        private static readonly Random rand = new();
        public static string GetIdleMessage(AssistantPersonality personality)
        {
            var messages = idleMessages[personality];
            return messages[rand.Next(messages.Length)];

        }
    }
}
