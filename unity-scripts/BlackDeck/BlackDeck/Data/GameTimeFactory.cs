using System;

namespace BlackDeck.Data;

public static class GameTimeFactory
{
	private static IDataPlayer _playerData;

	public static void Setup(IDataPlayer playerData)
	{
	}

	public static IGameTime Create(DateTime dateTime)
	{
		return null;
	}
}
