public class Orm
{
    private Database database;

    public Orm(Database database)
    {
        this.database = database;
    }

    public void Write(string data)
    {
        try
        {
            this.database.BeginTransaction();
            this.database.Write(data);
            this.database.EndTransaction();
        }
        finally
        {
            this.database.Dispose();
        }
    }

    public bool WriteSafely(string data)
    {
        var success = true;
        try
        {
            this.database.BeginTransaction();
            this.database.Write(data);
            this.database.EndTransaction();
        }
        catch
        {
            success = false;
        }
        finally
        {
            this.database.Dispose();
        }
        return success;
    }
}
