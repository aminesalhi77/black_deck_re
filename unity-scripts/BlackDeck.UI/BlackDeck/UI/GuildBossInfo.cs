using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossInfo : BaseElement
{
	[SerializeField]
	private GuildBossFrameCard guildBossFrameCard;

	[SerializeField]
	private GuildBossHpPanel guildBossHpPanel;

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, bool isOverrideDamage = false, long damage = 0L)
	{
	}

	public override void ResetElement()
	{
	}
}
