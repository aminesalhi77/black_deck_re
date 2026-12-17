using Nakama;

namespace BlackDeck.Network;

public class NakamaLoggerDebug : Nakama.ILogger
{
	public void DebugFormat(string format, params object[] args)
	{
	}

	public void ErrorFormat(string format, params object[] args)
	{
	}

	public void InfoFormat(string format, params object[] args)
	{
	}

	public void WarnFormat(string format, params object[] args)
	{
	}
}
