using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigLootMiniGame : IConfigLootMiniGame
{
	[SerializeField]
	private string _lootImage;

	[SerializeField]
	private string _transformationImage;

	[SerializeField]
	private ConfigLootFactorMiniGame _lootFactor;

	public string LootImage => null;

	public string TransformationImage => null;

	public IConfigLootFactorMiniGame LootFactor => null;

	internal ConfigLootMiniGame(LootFactorType type, int factorValue)
	{
	}

	internal ConfigLootMiniGame(string lootImage, string transformationImage, string factorType, int factorValue)
	{
	}
}
