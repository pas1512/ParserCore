namespace WebDataParcerCore.XPathMaker
{
    internal class XPath
    {
        private string _data;

        public string GetRelative() => "." + _data;
        public string GetAbsolute() => _data;

        public static XPath Close(string data, XAttr? attribute = null)
        {
            string slctData = $"/{data}" + attribute?.ToString();
            return new XPath() { _data = slctData };
        }

        public static XPath Deep(string data, XAttr? attribute = null)
        {
            string slctData = $"//{data}" + attribute?.ToString();
            return new XPath() { _data = slctData };
        }

        public XPath C(string data, XAttr? attribute = null)
        {
            return new XPath() 
            { 
                _data = _data + $"/{data}" + attribute?.ToString()
            };
        }

        public XPath D(string data, XAttr? attribute = null)
        {
            return new XPath() 
            {
                _data = _data + $"//{data}" + attribute?.ToString()
            };
        }

        public override string ToString()
        {
            return GetAbsolute();
        }
    }
}
