using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigCardMiniGame : IConfigCardMiniGame
{
	[SerializeField]
	private string _cardImage;

	[SerializeField]
	private int _cardPower;

	[SerializeField]
	private List<ConfigLootMiniGame> _loots;

	public string CardImage => null;

	public int CardPower => 0;

	public IReadOnlyList<IConfigLootMiniGame> Loots => null;

	internal ConfigCardMiniGame(string cardImage, int cardPower, List<ConfigLootMiniGame> loots)
	{
	}

	internal void AddRangeLoot(List<ConfigLootMiniGame> loots)
	{
	}
}
