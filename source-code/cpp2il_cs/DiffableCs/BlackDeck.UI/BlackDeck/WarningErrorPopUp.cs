namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WarningErrorPopUp : BaseWindowWithData<WarningErrorWindowData>
{
	[SerializeField]
	private StaticButton closeButton; //Field offset: 0x120
	[SerializeField]
	private GameObject closeButtonState; //Field offset: 0x128
	[SerializeField]
	private GameObject createNewAccountState; //Field offset: 0x130
	[SerializeField]
	private GameObject switchToProdState; //Field offset: 0x138
	[SerializeField]
	private TextMeshProUGUI labelText; //Field offset: 0x140
	[SerializeField]
	private TextMeshProUGUI descriptionText; //Field offset: 0x148
	[SerializeField]
	private TextMeshProUGUI buttonText; //Field offset: 0x150
	[SerializeField]
	private TextMeshProUGUI createNewAccountButtonText; //Field offset: 0x158

	private bool IsLoading
	{
		private get { } //Length: 100
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WarningErrorPopUp() { }

	private bool get_IsLoading() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public void OnCreateNewAccount() { }

	protected virtual void OnOpen() { }

	public void OnSwitchToProdTap() { }

	public void SendEmail() { }

}

