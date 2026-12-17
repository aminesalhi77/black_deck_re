using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildBossDifficulty", menuName = "ScriptableObject/Guilds/GuildBoss/ConfigGuildBossDifficulty", order = 104)]
public class ConfigGuildBossDifficulty : BaseConfig, IConfigGuildBossDifficulty
{
	[SerializeField]
	internal ConfigEnums.GuildBossDifficulty difficulty;

	[SerializeField]
	internal StageCardsConfig bossCard;

	[SerializeField]
	internal int bossHp;

	[SerializeField]
	internal string cardPoolTag;

	[SerializeField]
	internal List<ConfigGuildBossCard> cards;

	[SerializeField]
	internal ConfigGuildBossReward reward;

	[SerializeField]
	internal Color color;

	internal List<IConfigGuildBossCard> _randomCards;

	public ConfigEnums.GuildBossDifficulty Difficulty => ConfigEnums.GuildBossDifficulty.None;

	public int BossHp => 0;

	public string CardPoolTag => null;

	public Color Color => default;

	public IReadOnlyList<IConfigGuildBossCard> Cards => null;

	public IStageCardsConfig BossCard => null;

	public IConfigGuildBossReward Reward => null;

	public IConfigGuildBossCard GetRandomCard(IReadOnlyList<string> cardNames)
	{
		return null;
	}
}
