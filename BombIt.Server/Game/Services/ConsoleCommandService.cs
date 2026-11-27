using BombIt.Server.Game.Facade;

namespace BombIt.Server.Game.Services;

// Interpreter Pattern - Client: skaito komandas is serverio konsoles
public class ConsoleCommandService : BackgroundService
{
    private readonly GameFacade _game;

    public ConsoleCommandService(GameFacade game)
    {
        _game = game;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("Konsoles komandos: players | kill <vardas> | time <sekundes> | endround | save | restore  (kelias atskirti ;)");
        while (!stoppingToken.IsCancellationRequested)
        {
            // Console.ReadLine() blokuoja, todel laukiame jo atskirai nuo serverio sustabdymo
            var readTask = Task.Run(Console.ReadLine);
            var finished = await Task.WhenAny(readTask, Task.Delay(Timeout.Infinite, stoppingToken));
            if (finished != readTask) break;

            var line = readTask.Result;
            if (line is null) break;
            if (string.IsNullOrWhiteSpace(line)) continue;

            foreach (var output in _game.ExecuteConsoleCommand(line))
                Console.WriteLine($"> {output}");
        }
    }
}