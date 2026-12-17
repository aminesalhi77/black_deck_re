namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossHpPanel : BaseElement
{
	private const string InfinityString = "<sprite name=Infinity>"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text hpText; //Field offset: 0x30
	[SerializeField]
	private Slider hpSlider; //Field offset: 0x38
	[SerializeField]
	private GameObject infinityState; //Field offset: 0x40
	private IFeatureGuilds _featureGuilds; //Field offset: 0x48
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x50
	private IConfigGuildBoss _bossConfig; //Field offset: 0x58
	private IConfigGuildBossDifficulty _bossDifficultyConfig; //Field offset: 0x60
	private bool _isOverrideDamage; //Field offset: 0x68
	private long _damage; //Field offset: 0x70

	public GuildBossHpPanel() { }

	public virtual void OnCreate() { }

	private void OnGuildBossesChanged() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, bool isOverrideDamage = false, long damage = 0) { }

	public void Setup(long value, long valueMax) { }

	private void SetupInternal(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig) { }

}

