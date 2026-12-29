public struct CurrencyAmount
{
    private decimal amount;
    private string currency;

    public CurrencyAmount(decimal amount, string currency)
    {
        this.amount = amount;
        this.currency = currency;
    }

    // TODO: implement equality operators
    public static bool operator ==(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
        {
            throw new ArgumentException("Mismatched currencies");
        }

        return (amount1.amount == amount2.amount);
    }

    public static bool operator !=(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        return !(amount1 == amount2);
    }

    // TODO: implement comparison operators
    public static bool operator >(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
        {
            throw new ArgumentException("Mismatched currencies");
        }

        return (amount1.amount > amount2.amount);
    }

    public static bool operator <(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        return !(amount1>amount2);
    }
    // TODO: implement arithmetic operators
    public static CurrencyAmount operator +(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
        {
            throw new ArgumentException("Mismatched currencies");
        }

        return new CurrencyAmount(amount1.amount+amount2.amount, amount1.currency);
    }

    public static CurrencyAmount operator -(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
        {
            throw new ArgumentException("Mismatched currencies");
        }

        return new CurrencyAmount(amount1.amount-amount2.amount, amount1.currency);
    }

    public static CurrencyAmount operator *(CurrencyAmount amount1, decimal amount2)
    {
        return new CurrencyAmount(amount1.amount*amount2, amount1.currency);
    }

    public static CurrencyAmount operator /(CurrencyAmount amount1, decimal amount2)
    {
        return new CurrencyAmount(amount1.amount/amount2, amount1.currency);
    }

    public static CurrencyAmount operator *(decimal amount1, CurrencyAmount amount2)
    {
        return new CurrencyAmount(amount1*amount2.amount, amount2.currency);
    }

    public static CurrencyAmount operator /(decimal amount1, CurrencyAmount amount2)
    {
        return new CurrencyAmount(amount1/amount2.amount, amount2.currency);
    }
    
    // TODO: implement type conversion operators
    public static implicit operator double(CurrencyAmount amount)
    {
        return (double)amount.amount;
    }

    public static implicit operator decimal(CurrencyAmount amount)
    {
        return (decimal)amount.amount;
    }
}
