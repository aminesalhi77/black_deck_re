using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigBattlePuzzle : IConfigBattlePuzzle
{
	[SerializeField]
	private int _starAmount;

	[SerializeField]
	private ConfigMiniGame _configMiniGame;

	public int StarAmount => 0;

	public IConfigMiniGame ConfigMiniGame => null;

	internal ConfigBattlePuzzle(int starAmount, ConfigMiniGame configMiniGame)
	{
	}
}
