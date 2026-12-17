namespace BlackDeck.UI;

public class GuildsUnlockedPopUp : UnlockedPopUp, IGuildWindow
{
	[Nullable(1)]
	private IFeatureGuilds _featureGuilds; //Field offset: 0x148

	public GuildsUnlockedPopUp() { }

	[CompilerGenerated]
	private void <OnGoGuildsTap>b__3_0() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	public void OnGoGuildsTap() { }

}

