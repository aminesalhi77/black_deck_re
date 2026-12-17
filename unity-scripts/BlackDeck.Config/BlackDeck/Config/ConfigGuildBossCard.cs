using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildBossCard : IConfigGuildBossCard
{
	[SerializeField]
	internal StageCardsConfig card;

	[SerializeField]
	internal int weight;

	[SerializeField]
	internal int limit;

	public IStageCardsConfig Card => null;

	public int Weight => 0;

	public int Limit => 0;

	public ConfigGuildBossCard(string cardId)
	{
	}
}
