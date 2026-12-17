namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossRulesPopUp : RulesPopUp
{
	[SerializeField]
	private GuildBossPanel guildBossPanel; //Field offset: 0x130
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x138

	public GuildBossRulesPopUp() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

}

