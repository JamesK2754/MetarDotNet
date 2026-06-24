using System.CommandLine;
using System.CommandLine.Parsing;
using System.Security;
using MetarDotNet.Cli;

namespace MetarDotNet;

class MetarDotNet
{

    private RootCommand BuildCli()
    {

        Argument<string> icaoCode = new("ICAO")
        {
            Description = "The ICAO code of the airfield",
            Arity = ArgumentArity.ExactlyOne
        };

        RootCommand rootCommand = new("MetarDotNet");

        rootCommand.Arguments.Add(icaoCode);

        rootCommand.SetAction(ParseResult =>
        {
            string stationIcaoCode = ParseResult.GetValue(icaoCode)!;

            MetarCli metarCli = new();
            metarCli.StationActualReport(stationIcaoCode);
        });

        return rootCommand;
    }

    public void RunCommand(string[] args)
    {
        RootCommand commandInterface = this.BuildCli();
        commandInterface.Parse(args).Invoke();
    }

    static int Main(string[] args)
    {
        MetarDotNet instance = new();

        instance.RunCommand(args);

        return 1;
    }
}
