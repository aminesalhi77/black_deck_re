namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossUnlockedPopUp : UnlockedPopUp, IGuildWindow
{
	[SerializeField]
	private StaticButton bgButton; //Field offset: 0x148
	[SerializeField]
	private GameObject closeButtonState; //Field offset: 0x150
	[SerializeField]
	private GuildBossPanel guildBossPanel; //Field offset: 0x158
	private IFeatureGuildBoss _featureGuildBoss; //Field offset: 0x160
	private bool _isUnlockCloseButton; //Field offset: 0x168

	public GuildBossUnlockedPopUp() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public virtual void OnPageChanged() { }

	protected virtual void ResetWindow() { }

}

