public class RemoteControlCar
{
    private int batteryPercentage = 100;
    private int distanceDrivenInMeters = 0;
    private string[] sponsors = new string[0];
    private int latestSerialNum = 0;

    public void Drive()
    {
        if (batteryPercentage > 0)
        {
            batteryPercentage -= 10;
            distanceDrivenInMeters += 2;
        }
    }

    public void SetSponsors(params string[] sponsors)
    {
        this.sponsors = sponsors;
    }

    public string DisplaySponsor(int sponsorNum)
    {
        return this.sponsors[sponsorNum];
    }

    public bool GetTelemetryData(ref int serialNum,
        out int batteryPercentage, out int distanceDrivenInMeters)
    {
        var result = true;
        batteryPercentage = this.batteryPercentage;
        distanceDrivenInMeters = this.distanceDrivenInMeters;
        if (serialNum < this.latestSerialNum)
        {
            batteryPercentage = -1;
            distanceDrivenInMeters = -1;
            serialNum = this.latestSerialNum;
            result = false;
        }

        this.latestSerialNum = serialNum;
        
        return result;
    }

    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }
}

public class TelemetryClient
{
    private RemoteControlCar car;

    public TelemetryClient(RemoteControlCar car)
    {
        this.car = car;
    }

    public string GetBatteryUsagePerMeter(int serialNum)
    {
        int batteryPercentage=0;
        int distanceDrivenInMeters=0;
        bool hasTelemetryData = car.GetTelemetryData(ref serialNum, out batteryPercentage, out distanceDrivenInMeters);
        
        if ((!hasTelemetryData) || (distanceDrivenInMeters==0))
        {
            return "no data";
        }

        int result = (100-batteryPercentage)/distanceDrivenInMeters;
        
        return $"usage-per-meter={result}";
    }
}
