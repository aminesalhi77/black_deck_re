using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigStepMiniGame : IConfigStepMiniGame
{
	[SerializeField]
	private List<ConfigCardMiniGame> _enemies;

	public IReadOnlyList<IConfigCardMiniGame> Enemies => null;

	internal ConfigStepMiniGame(List<ConfigCardMiniGame> enemies)
	{
	}
}
