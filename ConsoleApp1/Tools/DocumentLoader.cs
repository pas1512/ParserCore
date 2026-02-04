using HtmlAgilityPack;
using System.Collections.Concurrent;

namespace WebDataParcerCore.Tools
{
    internal class DocumentLoader
    {
        private const string CLIENT_PLUG = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
        private static HttpClient _client;
        private static ConcurrentDictionary<string, DocumentLoader> _cache;

        private HtmlDocument _currentDocument;
        public HtmlDocument document => _currentDocument;

        static DocumentLoader()
        {
            _client = new HttpClient();
            _client.DefaultRequestHeaders.UserAgent.ParseAdd(CLIENT_PLUG);
            _cache = new ConcurrentDictionary<string, DocumentLoader>();
        }

        private DocumentLoader(HtmlDocument document)
        {
            _currentDocument = document;
        }

        public static async Task<DocumentLoader> LoadAsync(string path, bool useCache = false, bool test = false)
        {
            if(useCache && _cache.ContainsKey(path))
                return _cache[path];

            string htmlContent = "";

            try
            {
                if (test) Console.WriteLine($"Завантаження сторінки {path}...");
                htmlContent = await _client.GetStringAsync(path);
                if (test) Console.WriteLine($"Сторінку {path} завантажено!");
            }
            catch (Exception e)
            {
                if (test) Console.WriteLine($"Під час завантаження сторінки \"{path}\" сталася помилка: {e.Message}!");
                return null;
            }

            HtmlDocument htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(htmlContent);
            DocumentLoader reader = new DocumentLoader(htmlDocument);

            if(useCache) 
                _cache[path] = reader;

            return reader;
        }

        public static void ClearCache()
        {
            _cache.Clear();
        }

        public static void RealiseCache(string path)
        {
            if(_cache.ContainsKey(path))
                _cache.TryRemove(path, out _);
        }

        public void TestLoading()
        {
            Console.WriteLine("Перевірка завантаження!");

            if (_currentDocument == null)
            {
                Console.WriteLine("Документ не було завантажено!");
                return;
            }

            var title = _currentDocument.DocumentNode.SelectSingleNode("//title")?.InnerText;
            Console.WriteLine($"Заголовок сторінки: {title}");
        }

        public static async Task<string> DownloadFileAsync(string url, string folderPath, string fileName = null)
        {
            //try
            //{

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            Uri uri = ParseHelper.CreateSafeUri(url);

            if (uri == null)
                return null;

            if (string.IsNullOrEmpty(fileName))
                fileName = Path.GetFileName(uri.AbsolutePath);

            string fullPath = Path.Combine(folderPath, fileName);
            byte[] fileBytes = await _client.GetByteArrayAsync(url);

            await File.WriteAllBytesAsync(fullPath, fileBytes);

            Console.WriteLine($"[Файл] Збережено: {fileName}");
            return fullPath;

            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"[Файл] Помилка завантаження {url}: {ex.Message}");
            //    return "Error";
            //}
        }
    }
}
