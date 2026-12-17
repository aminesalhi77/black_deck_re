using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "GameDataConfig", menuName = "ScriptableObject/Configs/GameDataConfig", order = 0)]
internal class GameDataConfig : BaseConfig, IConfigGameData
{
	[SerializeField]
	[Header("GameData")]
	[FormerlySerializedAs("adTimingConfig")]
	private AdConfig adConfig;

	[SerializeField]
	private FightAnimationDataConfig fightAnimationDataConfig;

	[SerializeField]
	private ArenaPresetConfig arenaPresetConfig;

	public IConfigFightAnimationData FightAnimationDataConfig => null;

	public IAdConfig AdConfig => null;

	public IArenaPresetConfig ArenaPresetConfig => null;
}
