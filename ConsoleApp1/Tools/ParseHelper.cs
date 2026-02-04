using HtmlAgilityPack;
using WebDataParcerCore.XPathMaker;

namespace WebDataParcerCore.Tools
{
    internal static class ParseHelper
    {
        private const string DEFAULT_DATA = "Не знайдено";

        public static string GetAttributesString(this HtmlNode node)
        {
            if (node.Attributes == null) 
                return "";
            
            return string.Join(" ", node.Attributes.Select(a => $"{a.Name}='{a.Value}'"));
        }

        public static string GetDataSelf(this HtmlNode originNode, string attribute = "")
        {
            if (originNode == null)
                return DEFAULT_DATA;

            string rawValue = string.Empty;

            if (string.IsNullOrEmpty(attribute))
            {
                rawValue = originNode.InnerText;
            }
            else
            {
                var attr = originNode.Attributes[attribute];
                if (attr == null) return DEFAULT_DATA;
                rawValue = attr.Value;
            }

            return HtmlEntity.DeEntitize(rawValue).Trim();
        }

        public static string GetFirstChildData(this HtmlNode originNode, XPath path, string attribute = "")
        {
            var selectedNode = originNode.SelectSingleNode(path.GetRelative());
            return selectedNode.GetDataSelf(attribute);
        }

        public static string[] GetChildrenData(this HtmlNode originNode, XPath path, string attribute = "")
        {
            var selectedNode = originNode.SelectNodes(path.GetRelative());

            if (selectedNode == null)
                return [DEFAULT_DATA];

            return selectedNode.Select(sn => sn.GetDataSelf(attribute)).ToArray();
        }

        public static HtmlNode GetFirstChild(this HtmlNode originNode, XPath path)
        {
            return originNode.SelectSingleNode(path.GetRelative());
        }

        public static HtmlNode[] GetChildren(this HtmlNode originNode, XPath path)
        {
            var selectedNodes = originNode.SelectNodes(path.GetRelative());

            if (selectedNodes == null)
                return [];

            return selectedNodes.ToArray();
        }

        public static Uri CreateSafeUri(string rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl)) return null;

            string clean = System.Net.WebUtility.HtmlDecode(rawUrl);
            clean = clean.Trim().Replace("\n", "").Replace("\r", "").Replace("\t", "");

            if (Uri.TryCreate(clean, UriKind.Absolute, out Uri result))
                return result;

            Console.WriteLine($"[Error] Неможливо створити посилання з: '{clean}'");
            return null;
        }

        public static string GenerateFolderName(string imageUrl)
        {
            string[] names = imageUrl.Split('/');
            string[] parts = names[names.Length - 1].Split("_");
            int size = parts.Length;

            if (size == 0)
                return string.Empty;

            return parts[0].Trim().Split(".")[0];
        }
    }
}
