namespace MetarDotNet.Cli;

class MetarCli
{
    public void StationActualReport(string stationIcaoCode)
    {
        Console.WriteLine($"Getting the latest METAR for {stationIcaoCode}");
    }
}