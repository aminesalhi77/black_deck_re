namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SummonNotEnoughPopUp : BaseWindowWithData<SummonNotEnoughPopUpData>, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x120
	[SerializeField]
	private DownloadImage chipIcon; //Field offset: 0x128
	[SerializeField]
	private TMP_Text infoText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text buttonText; //Field offset: 0x138
	private int _priceGem; //Field offset: 0x140
	private bool _isChipSummon; //Field offset: 0x144

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SummonNotEnoughPopUp() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	public void OnSummonTap() { }

	public virtual void ResetElement() { }

}

