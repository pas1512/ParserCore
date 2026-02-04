using HtmlAgilityPack;
using WebDataParcerCore.Tools;

namespace WebDataParcerCore.Parcing
{
    internal class WebScraper
    {
        private string _url;
        private ParseTemplate _template;

        public WebScraper(string url, ParseTemplate template)
        {
            _url = url;
            _template = template;
        }

        public async Task<ParserResult> StartParcingAsync(bool enableTest = false)
        {
            DocumentLoader loader = await DocumentLoader.LoadAsync(_url, test: enableTest);
            HtmlNode node = loader.document.DocumentNode;
            ParserResult[] result = await ParseAsync(_template, node, enableTest);
            return new ParserResult(_template.name, result);
        }

        private async Task<ParserResult> ParseFieldsAsync(ParseTemplate template, HtmlNode current, bool enableTest = false)
        {
            ParseTemplate[] templates = template.nextTepmlates;
            ParserResult[] fields = new ParserResult[templates.Length];

            for (int i = 0; i < templates.Length; i++)
            {
                ParserResult[] fieldData = await ParseAsync(templates[i], current, enableTest);
                fields[i] = new ParserResult(templates[i].name, fieldData);
            }

            if (enableTest) Console.WriteLine($"Node {template.name} is parsed!");
            return new ParserResult(template.name, fields);
        }

        private async Task<ParserResult[]> ParseAsync(ParseTemplate template, HtmlNode current, bool enableTest = false)
        {
            if(template.isData || template.isLink)
            {
                string[] parcedData = template.GetData(current);

                if(template.isData)
                {
                    if (enableTest) Console.WriteLine($"Node {template.name} is parsed!");
                    return parcedData.Select((str, i) =>
                    {
                        string name = parcedData.Length == 1 ? template.name : $"Item#{i}";
                        return new ParserResult(name, str);
                    }).ToArray();
                }

                ParserResult[] loadedPages = new ParserResult[parcedData.Length];

                for (int i = 0; i < parcedData.Length; i++)
                {
                    DocumentLoader loader = await DocumentLoader.LoadAsync(parcedData[i], test: enableTest);
                    HtmlNode loadedPage = loader.document.DocumentNode;
                    loadedPages[i] = await ParseFieldsAsync(template, loadedPage, enableTest); 
                }

                return loadedPages;
            }

            HtmlNode[] findedNodes = template.GetNextNodes(current);
            ParserResult[] parcedNodes = new ParserResult[findedNodes.Length];

            for(int i = 0; i < findedNodes.Length; i++)
                parcedNodes[i] = await ParseFieldsAsync(template, findedNodes[i], enableTest);

            return parcedNodes;
        }

    }
}