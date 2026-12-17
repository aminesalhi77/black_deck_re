using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal sealed class ConfigArenaLeagueDp : IConfigArenaLeagueDp
{
	[SerializeField]
	private DataTypes.Leagues league;

	[SerializeField]
	private int[] deckPower;

	[SerializeField]
	private int[] cups;

	[SerializeField]
	private int dailyLossesCount;

	public DataTypes.Leagues League => DataTypes.Leagues.Unknown;

	public int[] DeckPower => null;

	public int[] Cups => null;

	public int DailyLossesCount => 0;
}
