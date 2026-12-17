namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsPanelButton : PoolElement
{
	private const string textLocalizationKey = "Windows.Event.{0}.Tab"; //Field offset: 0x0
	[SerializeField]
	private SwapStateButton swapStateButton; //Field offset: 0x50
	[SerializeField]
	private TMP_Text tabText; //Field offset: 0x58
	[SerializeField]
	private DownloadImage tabImageLeft; //Field offset: 0x60
	[SerializeField]
	private DownloadImage tabImageRight; //Field offset: 0x68
	[SerializeField]
	[Space]
	private Alert alert; //Field offset: 0x70
	private Action _onClickCallback; //Field offset: 0x78
	private ILocalization _localization; //Field offset: 0x80

	public SwapStateButton Button
	{
		 get { } //Length: 8
	}

	public LiveOpsPanelButton() { }

	public SwapStateButton get_Button() { }

	public void OnClick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetClickability(bool isClickable) { }

	public void Setup(IConfigLiveOpsGroup config, Action onClickCallback) { }

	public void SetupAlert(int alertCount) { }

	[NullableContext(2)]
	private void SetupBackground(string imageKey) { }

}

