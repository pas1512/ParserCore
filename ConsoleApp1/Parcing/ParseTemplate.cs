using HtmlAgilityPack;
using WebDataParcerCore.Tools;
using WebDataParcerCore.XPathMaker;

namespace WebDataParcerCore.Parcing
{
    internal class ParseTemplate
    {
        private ParseTemplate[] _nexts;
        private XPath _path;
        private int? _searchSize;
        private string _name;
        private string _attribute;
        private Func<string, string> _parcer;
        private bool _isLink;
        public bool _isData;

        public bool isData => _isData;
        public bool isLink => _isLink;
        public string name => _name;
        public int? searchSize => _searchSize;
        public ParseTemplate[] nextTepmlates => _nexts;

        private ParseTemplate() { }

        public static ParseTemplate Link(string name, XPath xPath, Func<string, string> parcer, ParseTemplate[] nexts, string attribute = "", int? searchSize = null)
        {
            return new ParseTemplate()
            {
                _name = name,
                _path = xPath,
                _attribute = attribute,
                _parcer = parcer,
                _isLink = true,
                _searchSize = searchSize is > 0 ? searchSize : null,
                _nexts = nexts,
                _isData = false
            };
        }

        public static ParseTemplate Node(string name, XPath xPath, ParseTemplate[] nexts = null, Func<string, string> parcer = null, string attribute = "", int? searchSize = null)
        {
            return new ParseTemplate()
            {
                _name = name,
                _path = xPath,
                _attribute = attribute,
                _parcer = parcer ?? (s => s),
                _isLink = false,
                _searchSize = searchSize is > 0 ? searchSize : null,
                _nexts = nexts,
                _isData = nexts == null || nexts.Length == 0
            };
        }

        public int GetIndex(ParseTemplate next)
            => Array.IndexOf(_nexts, next);

        public string[] GetData(HtmlNode currentNode)
        {
            var children = currentNode.GetChildrenData(_path, _attribute);

            if(_searchSize != null)
                return children.Take(_searchSize.Value).Select(hn => _parcer(hn)).ToArray();
            
            return children.Select(hn => _parcer(hn)).ToArray();
        }

        public HtmlNode[] GetNextNodes(HtmlNode currentNode)
        {
            var children = currentNode.GetChildren(_path);

            if (_searchSize != null)
                return children.Take(_searchSize.Value).ToArray();

            return children;
        }

        public bool HaveNexts(out ParseTemplate[] nexts, out int count)
        {
            if(_nexts != null && _nexts.Length > 0)
            {
                nexts = _nexts;
                count = _nexts.Length;
                return true;
            }

            nexts = null;
            count = -1;
            return false;
        }
    }
}