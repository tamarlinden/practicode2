using HtmlCrawler;
using System.Text.RegularExpressions;
using System.Linq;
using System.Collections.Generic;
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("enter a URL");
        string url= Console.ReadLine();
        var html = await Load(url);

        List<string>tags = splitHtmlTags(html);
        HtmlElement root = buildTree(tags);

        Console.WriteLine("enter a css tag");
        string query = Console.ReadLine();
        var foundElements = root.QuerySelector(Selector.FromString(query));
        Console.WriteLine("foundElements" );
        foreach(var element in foundElements)
        {
            Console.WriteLine($"Tag: {element.Name} Id: { element.Id} classes: {string.Join(",",element.Classes)} InnerHtml: {element.GetInnerHtml()}" );
        }
    }
    static async Task<string> Load(string url)
    {
        using HttpClient client = new HttpClient();
        var response = await client.GetAsync(url);
        var html = await response.Content.ReadAsStringAsync();
        return html;
    }
    static List<string> splitHtmlTags(string html)
    {
        // Capture both tags and text nodes so we can build InnerHtml
        var matches = Regex.Matches(html, "(<[^>]+>)|([^<]+)");
        var tokens = new List<string>();
        foreach (Match m in matches)
        {
            var v = m.Value;
            if (string.IsNullOrWhiteSpace(v))
                continue;
            tokens.Add(v);
        }
        return tokens;
    }

    static HtmlElement buildTree(List<string> htmlTags)
    {
        HtmlElement root = new HtmlElement { Name = "root" };
        HtmlElement current = root;

        Regex attrRegex = new Regex(@"(\w+)=""(.*?)""");
        foreach (var token in htmlTags)
        {
            if (string.IsNullOrWhiteSpace(token))
                continue;

            if (!token.StartsWith("<"))
            {
                // text node: create a child text node to preserve order
                var text = token;
                var textNode = new HtmlElement { Name = "#text", InnerHtml = text, Parent = current };
                current.Children.Add(textNode);
                continue;
            }

            string trimmed = token.Trim('<', '>').Trim();
            if (string.IsNullOrEmpty(trimmed))
                continue;
            if (trimmed.StartsWith("/"))
            {
                current = current.Parent ?? root;
                continue;
            }
            string firstWord = trimmed.Split(' ')[0];

            if (firstWord.StartsWith("!") || firstWord.StartsWith("?"))
                continue;

            HtmlElement newElement = new HtmlElement();
            newElement.Name = firstWord;

            string rest = trimmed.Substring(firstWord.Length).Trim();
            foreach (Match m in attrRegex.Matches(rest))
            {
                string key = m.Groups[1].Value;
                string value = m.Groups[2].Value;

                newElement.Attributes.Add($"{key}={value}");

                if (key == "id")
                    newElement.Id = value;
                if (key == "class")
                    newElement.Classes.AddRange(value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            }

            newElement.Parent = current;
            current.Children.Add(newElement);

            if (HtmlHelper.Iinstance.SelfClosingTags.Contains(firstWord) || trimmed.EndsWith("/"))
                continue;
            current = newElement;
        }
        return root;
    }

}
