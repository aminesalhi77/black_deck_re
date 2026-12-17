namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class NoPassSkipTicketsWindow : BaseWindow
{
	private const string Localization = "Windows.AutoGrinding.Info."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TextMeshProUGUI textBody; //Field offset: 0x118
	[SerializeField]
	[Space]
	private GameObject vipIcon; //Field offset: 0x120
	[SerializeField]
	private GameObject shopButton; //Field offset: 0x128
	[SerializeField]
	private DownloadImage subscriptionImage; //Field offset: 0x130

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public NoPassSkipTicketsWindow() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	public void OnShopButtonClick() { }

	public virtual void ResetElement() { }

}

