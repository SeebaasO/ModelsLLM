namespace ChatGPT.Models.Response
{
    public class Settings
    {
        public string? Promt { get; set; }
        public string? Context { get; set; }        
        public string? ApiKeyChatGPT { get; set; }
        public string? ApiKeyGemini { get; set; }
        public string? ModelGemini { get; set; }
        public string? UrlOllama { get; set; }
    }
}
