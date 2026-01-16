using System.Linq;
namespace DesktopAssistant
{
    public class AssistantCommand
    {
        public string Trigger { get; set; } = "";
        public string Uri { get; set; } = "";
        public string Guidance { get; set; } = "";
        public bool IsEnabled { get; set; } = true;
        public List<string> Keywords { get; set; } = new();
        
        public string KeywordsText
        {
            get => string.Join(", ", Keywords);
            set
            {
                Keywords = value
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim().ToLower())
                    .Distinct()
                    .ToList();
            }
        }
       
    }
}
