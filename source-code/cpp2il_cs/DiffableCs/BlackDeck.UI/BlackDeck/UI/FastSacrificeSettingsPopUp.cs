namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FastSacrificeSettingsPopUp : BaseWindow, IAnalyticsWindow
{
	[SerializeField]
	private Toggle button1Status; //Field offset: 0x118
	[SerializeField]
	private Toggle button2Status; //Field offset: 0x120
	[SerializeField]
	private Toggle button3Status; //Field offset: 0x128
	private IFeatureSettings _featureSettings; //Field offset: 0x130

	public override IReadOnlyDictionary<String, Object> ScreenShowAnalytics
	{
		 get { } //Length: 104
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public FastSacrificeSettingsPopUp() { }

	public override IReadOnlyDictionary<String, Object> get_ScreenShowAnalytics() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	public void OnUseBrewTap() { }

	public void OnUseEpicTap() { }

	public void OnUseRareTap() { }

}

