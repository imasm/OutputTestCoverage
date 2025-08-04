using System.Xml.Linq;

if (args.Length < 1)
{
    Console.Error.WriteLine("You have to provide the directory containing your coverage reports.");
    Environment.Exit(2);
}

var reportsDir = args[0];
double totalCoverage = 0;
int count = 0;
Console.WriteLine($"Looking for coverage reports in: {reportsDir}");
string[] xmlFiles = Directory.Exists(reportsDir)
    ? Directory.GetFiles(reportsDir, "*.xml", SearchOption.AllDirectories)
    : Array.Empty<string>();

foreach (var file in xmlFiles)
{
    Console.WriteLine($"Found coverage report: {file}");
    try
    {
        var doc = XDocument.Load(file);
        var lineRateAttr = doc.Root?.Attribute("line-rate")?.Value;
        if (lineRateAttr == null)
        {
            // Try to find in first two lines (like the bash script)
            var firstLines = File.ReadLines(file).Take(2);
            var line = firstLines.FirstOrDefault(l => l.Contains("line-rate"));
            if (line != null)
            {
                var start = line.IndexOf("line-rate=\"") + "line-rate=\"".Length;
                var end = line.IndexOf('"', start);
                lineRateAttr = line.Substring(start, end - start);
            }
        }
        if (double.TryParse(lineRateAttr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double lineRate))
        {
            var coverage = lineRate * 100;
            Console.WriteLine($"PARTIAL_COVERAGE: {coverage:0.00}");
            count++;
            totalCoverage += coverage;
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error processing {file}: {ex.Message}");
    }
}

Console.WriteLine($"Found a total of {count} report(s)");
if (count > 0)
    Console.WriteLine($"TOTAL_COVERAGE={totalCoverage / count:0.00}");
else
    Console.WriteLine("TOTAL_COVERAGE=0.00");
