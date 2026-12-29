public static class CentralBank
{    
    public static string DisplayDenomination(long @base, long multiplier)
    {
        var result = String.Empty;
        try
        {
            result = (checked(@base * multiplier)).ToString();
        }
        catch (OverflowException oEx)
        {
            result = "*** Too Big ***";
        }

        return result;
    }

    public static string DisplayGDP(float @base, float multiplier)
    {
        if (float.IsInfinity(@base))
        {
            return "Infinity";
        }
    
        float result = @base * multiplier;
    
        if (float.IsInfinity(result))
        {
            return "*** Too Big ***";
        }
    
        return result.ToString();
    }

    public static string DisplayChiefEconomistSalary(decimal salaryBase, decimal multiplier)
    {
        try
        {
            return (salaryBase * multiplier).ToString();
        }
        catch (OverflowException)
        {
            return "*** Much Too Big ***";
        }
    }
}
