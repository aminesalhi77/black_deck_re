namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossMapPanel : BaseElement
{
	[SerializeField]
	private GuildBossPanel normalPanel; //Field offset: 0x30
	[SerializeField]
	private GuildBossPanel disabledPanel; //Field offset: 0x38
	[SerializeField]
	private GameObject normalState; //Field offset: 0x40
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x48
	[SerializeField]
	private GameObject alertState; //Field offset: 0x50
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x58
	private IConfigGuildBoss _bossConfig; //Field offset: 0x60

	public GuildBossMapPanel() { }

	public virtual void OnCreate() { }

	private void OnGuildBossChestClaimed(GuildBossType bossType, GuildBossDifficulty _) { }

	private void OnGuildBossesStateChanged() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBoss bossConfig) { }

	private void UpdateInfo() { }

}

