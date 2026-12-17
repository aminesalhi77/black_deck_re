using System;

namespace BlackDeck.Data;

public class DataFeatureTimer : DataFeatureBase
{
	public DateTime GetTime()
	{
		return default;
	}

	public DateTime GetTime(IDataPlayer dataPlayer)
	{
		return default;
	}

	public TimeSpan GetPassedTime(DateTime dataTime)
	{
		return default;
	}

	public DateTime GetUtcTime()
	{
		return default;
	}

	public DateTime GetServerTime()
	{
		return default;
	}
}
