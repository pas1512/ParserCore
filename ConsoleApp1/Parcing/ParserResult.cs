using System.Text;
using System.Text.Json.Serialization;

namespace WebDataParcerCore.Parcing
{
    internal class ParserResult
    {
        [JsonInclude] private string _name;
        public string name => _name;

        [JsonInclude] private string _value;
        public string value => _value;

        [JsonInclude] private ParserResult[] _nexts;
        public ParserResult[] nexts => _nexts;

        public ParserResult()
        {
            _name = string.Empty;
            _value = string.Empty;
            _nexts = null;
        }

        public ParserResult(string name, string value)
        {
            _name = name;
            _value = value;
        }

        public ParserResult(string name, ParserResult[] nexts)
        {
            _name = name;
            _nexts = nexts;
        }

        public string[] GetAll(Predicate<string> predicate)
        {
            List<string> result = new List<string>(100);
            GetAll(this, predicate, result);
            return result.ToArray();
        }

        private void GetAll(ParserResult parser, Predicate<string> predicate, List<string> buffer)
        {
            if(predicate(parser._value))
                buffer.Add(parser._value);

            if(parser._nexts != null)
            {
                foreach (var next in parser._nexts)
                    GetAll(next, predicate, buffer);
            }
        }

        private void ParseToString(StringBuilder builder, int t = 0)
        {
            string tab = new string('\t', t);

            if (_nexts == null || _nexts.Length == 0)
            {
                builder.Append(tab)
                    .Append("<").Append(_name).Append(">")
                    .Append(_value)
                    .Append("</").Append(_name).Append(">\n");
                return;
            }

            if(_nexts.Length == 1)
            {
                _nexts[0].ParseToString(builder, t);
                return;
            }

            builder.Append(tab).Append("<").Append(_name).Append(">\n");
            int size = _nexts.Length;

            for (int i = 0; i < size; i++)
                _nexts[i].ParseToString(builder, t + 1);

            builder.Append(tab).Append("</").Append(_name).Append(">\n");
        }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            ParseToString(builder, 0);
            return builder.ToString();
        }
    }
}
