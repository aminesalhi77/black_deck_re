namespace BlackDeck.UI;

public class KickedPopUp : BaseWindow, IGuildWindow
{
	private IFeatureGuilds _featureGuilds;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}
}
