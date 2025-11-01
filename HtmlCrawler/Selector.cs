namespace HtmlCrawler
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; }
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public Selector()
        {
            Classes = new List<string>();
        }

        /// <summary>
        /// ממיר מחרוזת CSS Selector לאוביקט Selector
        /// </summary>
        /// <param name="query">מחרוזת השאילתה</param>
        /// <returns>שורש העץ של הסלקטורים</returns>
        public static Selector FromString(string query)
        {
            var parts = query.Split(' '); // חלוקה לפי רמות
            Selector root = null;
            Selector current = null;

            foreach (var part in parts)
            {
                var s = new Selector();
                string temp = part;

                if (temp.Contains("#"))
                {
                    var split = temp.Split('#');
                    if (!string.IsNullOrEmpty(split[0]) && HtmlHelper.Iinstance.AllTags.Contains(split[0]))
                        s.TagName = split[0];

                    var idPart = split[1];
                    if (idPart.Contains("."))
                    {
                        var idSplit = idPart.Split('.');
                        s.Id = idSplit[0];
                        for (int i = 1; i < idSplit.Length; i++)
                            s.Classes.Add(idSplit[i]);
                    }
                    else
                    {
                        s.Id = idPart;
                    }
                }
                else if (temp.Contains("."))
                {
                    var classSplit = temp.Split('.');
                    if (!string.IsNullOrEmpty(classSplit[0]) && HtmlHelper.Iinstance.AllTags.Contains(classSplit[0]))
                        s.TagName = classSplit[0];

                    for (int i = 1; i < classSplit.Length; i++)
                        s.Classes.Add(classSplit[i]);
                }
                else
                {
                    if (HtmlHelper.Iinstance.AllTags.Contains(temp))
                        s.TagName = temp;
                }

                if (current != null)
                {
                    current.Child = s;
                    s.Parent = current;
                }
                else
                {
                    root = s;
                }

                current = s;
            }
            return root;
        }
    }
}
