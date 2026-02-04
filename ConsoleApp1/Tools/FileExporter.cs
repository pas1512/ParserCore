using System.Text;
using System.Text.Json;
using WebDataParcerCore.Parcing;

namespace WebDataParcerCore.Tools
{
    internal class FileExporter
    {
        public static void SaveToCsv(ParserResult rootResult, string filePath)
        {
            var sb = new StringBuilder();

            if (rootResult == null) return;

            var items = rootResult.nexts;

            if (items == null || items.Length == 0) return;

            var headers = GetHeaders(items[0]);
            sb.AppendLine(string.Join(";", headers));

            foreach (var item in items)
            {
                var values = GetValues(item);
                sb.AppendLine(string.Join(";", values));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"[Excel] Таблицю збережено: {filePath}");
        }

        private static List<string> GetHeaders(ParserResult item)
        {
            var headers = new List<string>();

            if (item.nexts == null || item.nexts.Length == 0)
            {
                headers.Add(item.name);
            }
            else
            {
                foreach (var child in item.nexts)
                {
                    headers.AddRange(GetHeaders(child));
                }
            }
            return headers;
        }

        private static List<string> GetValues(ParserResult item)
        {
            var values = new List<string>();

            if (item.nexts == null || item.nexts.Length == 0)
            {
                string cleanValue = item.value?.Replace(";", ",").Replace("\n", " ").Replace("\r", "").Trim();
                values.Add(cleanValue);
            }
            else
            {
                foreach (var child in item.nexts)
                {
                    values.AddRange(GetValues(child));
                }
            }
            return values;
        }
    
        public static void SaveToFile(string path, ParserResult result)
        {
            string data = JsonSerializer.Serialize(result);
            File.WriteAllText(path, data);
        }

        public static bool TryLoad(string path, out ParserResult data)
        {
            if(!File.Exists(path))
            {
                data = null;
                return false;
            }

            string fileData = File.ReadAllText(path);
            data = JsonSerializer.Deserialize<ParserResult>(fileData);
            Console.WriteLine(data);
            return data != null;
        }
    }
}
