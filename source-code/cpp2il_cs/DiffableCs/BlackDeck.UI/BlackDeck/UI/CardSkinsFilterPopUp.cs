namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CardSkinsFilterPopUp : BaseWindowWithData<CardSkinsFilterWindowData>
{
	[SerializeField]
	private TabsPanel typeTabsPanel; //Field offset: 0x120
	[SerializeField]
	private TabsPanel factionTabsPanel; //Field offset: 0x128
	[SerializeField]
	private TribesTabsPanel tribeTabsPanel; //Field offset: 0x130
	[SerializeField]
	private TabsPanel rarityTabsPanel; //Field offset: 0x138
	[SerializeField]
	private SwapStateButton resetButton; //Field offset: 0x140
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x148
	private Action<Int32, Int32, Int32, Int32> _callback; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardSkinsFilterPopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnApplyTap() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	public void OnResetTap() { }

	private void OnTabSelected(TabInfo _) { }

	protected virtual void ResetWindow() { }

	private void UpdateResetButton() { }

}

