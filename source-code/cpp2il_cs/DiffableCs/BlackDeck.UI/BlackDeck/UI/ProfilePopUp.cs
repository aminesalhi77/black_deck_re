namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProfilePopUp : BaseWindow
{
	[Header("Controller")]
	[SerializeField]
	private TabsPanel tabsPanel; //Field offset: 0x118
	[SerializeField]
	private RectTransform popUpRect; //Field offset: 0x120
	[SerializeField]
	private RectTransform tabsRect; //Field offset: 0x128
	[SerializeField]
	private RectTransform contentRect; //Field offset: 0x130
	[SerializeField]
	private GrowthFundWidget growthFundWidget; //Field offset: 0x138
	[SerializeField]
	private AccountTabContent accountTabContent; //Field offset: 0x140
	[SerializeField]
	private GrowthFundOfferPanel growthFundOfferPanel; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ProfilePopUp() { }

	protected virtual void AfterClose() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	protected virtual void ResetWindow() { }

}

