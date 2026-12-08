namespace BombIt.Server.Game.Events.Logging;

// Proxy Pattern - Virtual Proxy
// Atstovauja tikrajam ILogSink (Real Subject) ir sukuria jį tik pirmo Write() metu.
// Kadangi implementuoja ta pati ILogSink, GameEventLog (Bridge) apie proxy nieko nezino.
public sealed class LazyLogSinkProxy : ILogSink
{
    private readonly Lazy<ILogSink> _realSink;

    public LazyLogSinkProxy(Func<ILogSink> sinkFactory)
    {
        ArgumentNullException.ThrowIfNull(sinkFactory);
        _realSink = new Lazy<ILogSink>(sinkFactory, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public void Write(string line) => _realSink.Value.Write(line);
}