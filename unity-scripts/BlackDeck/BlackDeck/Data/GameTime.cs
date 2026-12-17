using System;

namespace BlackDeck.Data;

internal class GameTime : IGameTime
{
	private readonly IDataPlayer _playerData;

	public DateTime Now { get; }

	public GameTime(IDataPlayer playerData, DateTime dateTime)
	{
	}

	public DateTime GetServerTime(TimeSpan withShift)
	{
		return default;
	}

	public DateTime GetServerTime(IDataPlayer player)
	{
		return default;
	}

	public DateTime GetUtcTime(IDataPlayer player)
	{
		return default;
	}

	private TimeSpan GetServerCheatTimeShift(IDataPlayer player)
	{
		return default;
	}

	public DateTime Add(TimeSpan fromDays)
	{
		return default;
	}

	private static DateTime SafeAdd(DateTime baseTime, TimeSpan delta)
	{
		return default;
	}
}
