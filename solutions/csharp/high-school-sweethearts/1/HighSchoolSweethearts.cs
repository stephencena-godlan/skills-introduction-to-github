using System.Globalization;

public static class HighSchoolSweethearts
{
    public static string DisplaySingleLine(string studentA, string studentB)
    {
        return $"{studentA,29} ♡ {studentB,-29}";
    }

    public static string DisplayBanner(string initials1, string initials2)
    {
        var heart = new string[14];
        
        heart[0]=@"     ******       ******";
        heart[1]=@"   **      **   **      **";
        heart[2]=@" **         ** **         **";
        heart[3]=@"**            *            **";
        heart[4]=@"**                         **";
        heart[5] = $"**     {initials1.Trim()}  +  {initials2.Trim()}     **";
        heart[6]=@" **                       **";
        heart[7]=@"   **                   **";
        heart[8]=@"     **               **";
        heart[9]=@"       **           **";
        heart[10]=@"         **       **";
        heart[11]=@"           **   **";
        heart[12]=@"             ***";
        heart[13]=@"              *";
        
        return String.Join(Environment.NewLine,heart);
    }

    public static string DisplayGermanExchangeStudents(string studentA
        , string studentB, DateTime start, float hours)
    {
        return $"{studentA} and {studentB} have been dating since {start:dd.MM.yyyy} - that's {hours.ToString("N2", CultureInfo.GetCultureInfo("de-DE"))} hours";
    }
}
