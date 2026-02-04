using WebDataParcerCore.Tools;
using WebDataParcerCore.Parcing;
using WebDataParcerCore.XPathMaker;

string url = "";
string cacheFile = "cache.json";
string outputFile = "output.csv";

//HTML Template
DocumentLoader htmlDocument = await DocumentLoader.LoadAsync(url);
htmlDocument.TestLoading();

XPath cardPath = XPath.Deep("tegName", XAttr.Attr("class", "className"));
XPath cardPath2 = XPath.Deep("tegName", XAttr.Attr("class", "className2"));

ParseTemplate template = ParseTemplate.Node("Base", cardPath, nexts: [
    ParseTemplate.Node("Index", cardPath2),
]);

//Loading
ParserResult result = null;

if(FileExporter.TryLoad(cacheFile, out ParserResult loaded))
{
    Console.WriteLine("The file with the previous data already exists! Parse again? y/n");

    if (Console.ReadLine() != "y")
    {
        result = loaded;
        Console.WriteLine("Data uploaded successfully: \n" + result);
    }
}

if(result == null)
{
    WebScraper scraper = new WebScraper(url, template);
    result = await scraper.StartParcingAsync(enableTest: false);
    Console.WriteLine("Parsing was successful: \n" + result);
    FileExporter.SaveToFile(cacheFile, result);
    FileExporter.SaveToCsv(result, outputFile);
}