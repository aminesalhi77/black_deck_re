namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SelectAttributesPopUp : BaseWindowWithData<OfferPopUpWindowData>, ISubWindow
{
	[CompilerGenerated]
	private Action<Int32, Int32> OkTapEvent; //Field offset: 0x120
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x128
	[SerializeField]
	private TabsPanel tabsAttackTypePanel; //Field offset: 0x130
	[SerializeField]
	private TabsPanel tabsFactionPanel; //Field offset: 0x138
	[SerializeField]
	private OfferDeckPanel offerDeckPanel; //Field offset: 0x140
	[SerializeField]
	private AttackTypeIcon meleeAttackTypeIcon; //Field offset: 0x148
	[SerializeField]
	private AttackTypeIcon rangeAttackTypeIcon; //Field offset: 0x150
	private string _titleTextFormat; //Field offset: 0x158

	public event Action<Int32, Int32> OkTapEvent
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SelectAttributesPopUp() { }

	[CompilerGenerated]
	public void add_OkTapEvent(Action<Int32, Int32> value) { }

	public virtual WindowType get_WindowType() { }

	public void OnOkTap() { }

	protected virtual void OnOpen() { }

	[CompilerGenerated]
	public void remove_OkTapEvent(Action<Int32, Int32> value) { }

	protected virtual void ResetWindow() { }

}

