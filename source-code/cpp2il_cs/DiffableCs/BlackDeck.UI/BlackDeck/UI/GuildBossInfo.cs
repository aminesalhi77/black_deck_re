namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossInfo : BaseElement
{
	[SerializeField]
	private GuildBossFrameCard guildBossFrameCard; //Field offset: 0x30
	[SerializeField]
	private GuildBossHpPanel guildBossHpPanel; //Field offset: 0x38

	public GuildBossInfo() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, bool isOverrideDamage = false, long damage = 0) { }

}

