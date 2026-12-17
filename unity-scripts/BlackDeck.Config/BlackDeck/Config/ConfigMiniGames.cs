using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigMiniGames", menuName = "ScriptableObject/Configs/MiniGames/ConfigMiniGames", order = 0)]
internal class ConfigMiniGames : BaseConfig, IConfigMiniGames, IAutoConfigurable
{
	[SerializeField]
	private bool _isActive;

	[SerializeField]
	private int _withoutTutorialFingerPuzzleLevel;

	[SerializeField]
	private ConfigMiniGame _configLoadingMiniGameClassic;

	[SerializeField]
	private ConfigMiniGame _configLoadingMiniGameMahjong;

	[SerializeField]
	private List<ConfigBattlePuzzle> _configBattlePuzzles;

	public bool IsActive => false;

	public int WithoutTutorialFingerPuzzleLevel => 0;

	public IConfigMiniGame ConfigLoadingMiniGameClassic => null;

	public IConfigMiniGame ConfigLoadingMiniGameMahjong => null;

	public IReadOnlyList<IConfigBattlePuzzle> ConfigBattlePuzzles => null;

	internal static List<ConfigStepMiniGame> ReadClassicSteps(IReadOnlyList<string> columns, int gameConfigStartIndex)
	{
		return null;
	}

	internal static List<ConfigStepMiniGame> ReadMahjongSteps(IReadOnlyList<string> columns, int gameConfigStartIndex)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
