namespace HtmlCrawler
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> Attributes { get; set; }
        public List<string> Classes { get; set; }
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; }
        public HtmlElement()
        {
            Classes = new List<string>();
            Attributes = new List<string>();
            Children = new List<HtmlElement>();
        }
        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                HtmlElement current = queue.Dequeue();
                yield return current;
                foreach (var child in current.Children)
                    queue.Enqueue(child);
            }
        }
        public IEnumerable<HtmlElement> Ancestors()
        {
            HtmlElement current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }

        // Returns the reconstructed inner HTML of this element by serializing children.
        public string GetInnerHtml()
        {
            if ((Children == null || Children.Count == 0))
                return InnerHtml ?? string.Empty;

            var sb = new System.Text.StringBuilder();
            foreach (var child in Children)
            {
                if (child == null) continue;

                // text node convention: Name == "#text"
                if (string.Equals(child.Name, "#text", StringComparison.Ordinal))
                {
                    sb.Append(child.InnerHtml ?? string.Empty);
                    continue;
                }

                // element node
                sb.Append('<').Append(child.Name);

                if (child.Attributes != null && child.Attributes.Count > 0)
                {
                    foreach (var a in child.Attributes)
                    {
                        if (string.IsNullOrEmpty(a)) continue;
                        int idx = a.IndexOf('=');
                        if (idx > 0)
                        {
                            var key = a.Substring(0, idx);
                            var val = a.Substring(idx + 1);
                            sb.Append(' ').Append(key).Append("=\"").Append(val).Append('"');
                        }
                        else
                        {
                            sb.Append(' ').Append(a);
                        }
                    }
                }

                // self closing?
                if (HtmlHelper.Iinstance.SelfClosingTags != null && HtmlHelper.Iinstance.SelfClosingTags.Contains(child.Name))
                {
                    sb.Append(" />");
                    continue;
                }

                sb.Append('>');
                sb.Append(child.GetInnerHtml());
                sb.Append("</").Append(child.Name).Append('>');
            }

            return sb.ToString();
        }
    }
    internal static class HtmlElementExtensions
    {
        public static List<HtmlElement> QuerySelector(this HtmlElement element, Selector selector)
        {
            HashSet<HtmlElement> results = new HashSet<HtmlElement>();
            QuerySelectorRecursive(element, selector, results);
            return results.ToList();
        }

        private static void QuerySelectorRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            if (element == null || selector == null) return;

            var candidates = element.Descendants();

            foreach (var candidate in candidates)
            {
                if (MatchesSelector(candidate, selector))
                {
                    if (selector.Child == null)
                    {
                        results.Add(candidate);
                    }
                    else
                    {
                        QuerySelectorRecursive(candidate, selector.Child, results);
                    }
                }
            }
        }
        private static bool MatchesSelector(HtmlElement element, Selector selector)
        {
            if (selector.TagName != null && selector.TagName != element.Name)
                return false;
            if (selector.Id != null && selector.Id != element.Id)
                return false;
            if (selector.Classes != null && selector.Classes.Count > 0)
            {
                foreach (var cls in selector.Classes)
                {
                    if (!element.Classes.Contains(cls))
                        return false;
                }
            }
            return true;
        }
    }
}
