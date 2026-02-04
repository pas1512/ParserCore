namespace WebDataParcerCore.XPathMaker
{
    internal class XAttr
    {
        private string _data;

        private static string Make(string name, string value) => string.IsNullOrEmpty(value) ? "@" + name : $"contains(@{name},'{value}')";
        private static string MakeNot(string name, string value) => string.IsNullOrEmpty(value) ? $"not(@{name})" : $"not({Make(name, value)})";

        public static XAttr Attr(string name, string value = "")
        {
            return new XAttr()
            {
                _data = Make(name, value)
            };
        }

        public static XAttr Not(string name, string value = "")
        {
            return new XAttr()
            {
                _data = MakeNot(name, value)
            };
        }

        public XAttr And(string name, string value = "")
        {
            return new XAttr()
            {
                _data = _data + " and " + Make(name, value)
            };
        }

        public XAttr AndNot(string name, string value = "")
        {
            return new XAttr()
            {
                _data = _data + " and " + MakeNot(name, value)
            };
        }

        public XAttr Or(string name, string value = "")
        {
            return new XAttr()
            {
                _data = _data + " or " + Make(name, value)
            };
        }

        public XAttr OrNot(string name, string value = "")
        {
            return new XAttr()
            {
                _data = _data + " or " + MakeNot(name, value)
            };
        }

        public XAttr AndGroup(XAttr group)
        {
            return new XAttr()
            {
                _data = _data + $" and ({group._data.TrimStart('[')})"
            };
        }

        public XAttr AndGroupNot(XAttr group)
        {
            return new XAttr()
            {
                _data = _data + $" and not({group._data.TrimStart('[')})"
            };
        }

        public XAttr OrGroup(XAttr group)
        {
            return new XAttr()
            {
                _data = _data + $" or ({group._data.TrimStart('[')})"
            };
        }

        public XAttr OrGroupNot(XAttr group)
        {
            return new XAttr()
            {
                _data = _data + $" or not({group._data.TrimStart('[')})"
            };
        }

        public override string ToString()
        {
            return "[" + _data + "]";
        }
    }
}
