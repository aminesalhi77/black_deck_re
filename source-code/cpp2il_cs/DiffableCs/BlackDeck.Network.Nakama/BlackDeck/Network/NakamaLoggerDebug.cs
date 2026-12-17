namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public class NakamaLoggerDebug : ILogger
{

	public NakamaLoggerDebug() { }

	public override void DebugFormat(string format, Object[] args) { }

	public override void ErrorFormat(string format, Object[] args) { }

	public override void InfoFormat(string format, Object[] args) { }

	public override void WarnFormat(string format, Object[] args) { }

}

