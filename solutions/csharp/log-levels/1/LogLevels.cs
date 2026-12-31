static class LogLine
{
    public static string Message(string logLine) => logLine.Substring(logLine.IndexOf(":",0)+2).Trim();

    public static string LogLevel(string logLine)
    {
        var firstIndex = logLine.IndexOf("[",0)+1;
        var lastIndex = logLine.IndexOf("]",0);

        return logLine.Substring(firstIndex,lastIndex-firstIndex).ToLower();
    }

    public static string Reformat(string logLine) => $"{Message(logLine)} ({LogLevel(logLine)})";
}
