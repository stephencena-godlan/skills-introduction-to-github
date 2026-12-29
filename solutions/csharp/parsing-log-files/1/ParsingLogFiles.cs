using System.Linq;
using System.Text.RegularExpressions;

public class LogParser
{
    private static readonly string[] logLevels = new string[]{"TRC","DBG","INF","WRN","ERR","FTL"};
    private static readonly string pattern = $@"^\[({string.Join("|", logLevels.Select(Regex.Escape))})\] (.*)$";
    
    public bool IsValidLine(string text) => Regex.IsMatch(text,pattern);

    public string[] SplitLogLine(string text) => Regex.Split(text, @"<[\^*=-]*>");

    public int CountQuotedPasswords(string lines)
    {
        var log = Regex.Split(lines,Environment.NewLine);
        var total = 0;
        foreach(var line in log)
        {
            if (Regex.IsMatch(line, @"""[^""]*password[^""]*""", RegexOptions.IgnoreCase))
            {
                total++;
            }
        }
        return total;
    }

    public string RemoveEndOfLineText(string line) => Regex.Replace(line, @"end-of-line\d+", string.Empty);

    public string[] ListLinesWithPasswords(string[] lines)
    {
        return lines.Select(line =>
        {
            var match = Regex.Match(line, @"(?<!\S)password\S+", RegexOptions.IgnoreCase);
            var prefix = match.Success ? match.Value : "--------";
            return $"{prefix}: {line}";
        }).ToArray();
    }
}
