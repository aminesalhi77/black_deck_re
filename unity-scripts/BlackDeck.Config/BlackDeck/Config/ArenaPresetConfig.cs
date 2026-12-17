using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ArenaPresetConfig", menuName = "ScriptableObject/Configs/ArenaPresetConfig", order = 0)]
public class ArenaPresetConfig : BaseConfig, IArenaPresetConfig
{
	[SerializeField]
	private int presetBattlesCount;

	[SerializeField]
	private List<string> presetDecksJson;

	public int PresetBattlesCount => 0;

	public IReadOnlyList<string> PresetDecksJson => null;
}
