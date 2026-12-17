namespace Cysharp.Net.Http;

internal class YahaEventSource
{
	public static YahaEventSource Log { get; }

	public bool IsEnabled()
	{
		return false;
	}

	public void Trace(string message)
	{
	}

	public void Info(string message)
	{
	}

	public void Warning(string message)
	{
	}

	public void Error(string message)
	{
	}
}
