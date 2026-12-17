using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigMiniGame", menuName = "ScriptableObject/Configs/MiniGames/ConfigMiniGame", order = 0)]
internal class ConfigMiniGame : BaseConfig, IConfigMiniGame, ISerializationCallbackReceiver
{
	[SerializeField]
	private bool _closable;

	[SerializeField]
	private ConfigCardMiniGame _allyCard;

	[SerializeField]
	private List<ConfigStepMiniGame> _steps;

	[SerializeField]
	private List<DataLootConfig> _reward;

	[SerializeField]
	private MiniGameMode _mode;

	[SerializeField]
	[HideInInspector]
	private List<string> _stepsRaw;

	public MiniGameMode Mode => MiniGameMode.Unknown;

	public bool Closable => false;

	public IConfigCardMiniGame AllyCard => null;

	public IReadOnlyList<IConfigStepMiniGame> Steps => null;

	public IReadOnlyList<IDataLootConfig> Reward => null;

	internal void Initialize(ConfigCardMiniGame allyCard, List<ConfigStepMiniGame> steps, List<DataLootConfig> reward, bool closable, MiniGameMode mode)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
