using System.Text.Json;

namespace HtmlCrawler
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Iinstance => _instance;
        public string[] AllTags { get; set; }
        public string[] SelfClosingTags { get; set; }
        private HtmlHelper()
        {
            string allHtmlTags= File.ReadAllText("HtmlTags.json");
            string allVoidHtmlTags = File.ReadAllText("HtmlVoidTags.json");
            AllTags = JsonSerializer.Deserialize<string[]>(allHtmlTags);
            SelfClosingTags = JsonSerializer.Deserialize<string[]>(allVoidHtmlTags);    
        }

    }
}
