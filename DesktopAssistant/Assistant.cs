namespace DesktopAssistant
{
    class Assistant
    {
        public string Name { get; set; } = "Assistant";
        public AssistantPersonality Personality { get; set; } = AssistantPersonality.K;

        public string Speak(string message)
        {
            return PersonalityEngine.Format(Personality, message);
        }
        public string SpeakIdle()
        {
            return PersonalityEngine.GetIdleMessage(Personality);
        }
    }
}
