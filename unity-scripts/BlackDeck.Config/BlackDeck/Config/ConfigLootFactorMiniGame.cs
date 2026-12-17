using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigLootFactorMiniGame : IConfigLootFactorMiniGame
{
	[SerializeField]
	private LootFactorType _factorType;

	[SerializeField]
	private int _factorValue;

	public LootFactorType FactorType => (LootFactorType)0;

	public int FactorValue => 0;

	internal ConfigLootFactorMiniGame(LootFactorType factorType, int factorValue)
	{
	}
}
