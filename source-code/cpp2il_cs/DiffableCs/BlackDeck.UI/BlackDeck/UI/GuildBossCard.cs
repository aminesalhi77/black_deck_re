namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossCard : BattleCardUI
{
	[SerializeField]
	private GuildBossFrameCard guildBossFrameCard; //Field offset: 0xD8
	[SerializeField]
	private GuildBossHpPanel hpPanel; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text guildBossAbilityStepText; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private Transform backDarkParticleTransform; //Field offset: 0xF0
	[SerializeField]
	private ParticlePlay backDarkParticle; //Field offset: 0xF8
	private IFeatureBattle _featureBattle; //Field offset: 0x100
	private IConfigGuildBoss _bossConfig; //Field offset: 0x108
	private IConfigGuildBossDifficulty _bossDifficultyConfig; //Field offset: 0x110

	public GuildBossCard() { }

	public void EndAnimation() { }

	public virtual void OnCreate() { }

	public void PlayFx() { }

	public void SetAbilityStep(int value) { }

	public void SetHpProgress(long value, long valueMax) { }

	public void SetupGuildBoss(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig) { }

	protected virtual void SetupImage(string cardID) { }

	public void StartAnimation() { }

	public void StopFx() { }

}

