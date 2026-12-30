public class Orm : IDisposable
{
    private Database database;

    public Orm(Database database)
    {
        this.database = database;
    }

    public void Begin()
    {
        if (this.database.DbState != Database.State.Closed)
        {
            throw new InvalidOperationException("Database not in close state");
        }
        this.database.BeginTransaction();
    }

    public void Write(string data)
    {
        try
        {
            if (this.database.DbState != Database.State.TransactionStarted)
            {
                throw new InvalidOperationException("Database transaction not started");
            }
            this.database.Write(data);
        }
        catch (InvalidOperationException)
        {
            this.database.Dispose();
        }
    }

    public void Commit()
    {        
        try
        {
            this.database.EndTransaction();
        }
        catch (InvalidOperationException)
        {
            this.database.Dispose();
        }
    }

    public void Dispose()
    {
        this.database.Dispose();
    }
}
