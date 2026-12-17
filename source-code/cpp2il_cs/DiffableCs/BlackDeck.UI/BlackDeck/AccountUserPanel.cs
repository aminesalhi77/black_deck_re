namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class AccountUserPanel : PoolElement
{
	private const string Localization = "PopUps.Account.Selection."; //Field offset: 0x0
	[SerializeField]
	private DownloadImage accountTypeIcon; //Field offset: 0x50
	[SerializeField]
	private DownloadImage userIcon; //Field offset: 0x58
	[SerializeField]
	private Image border; //Field offset: 0x60
	[SerializeField]
	[Space]
	private TextMeshProUGUI rankText; //Field offset: 0x68
	[SerializeField]
	private TextMeshProUGUI usernameText; //Field offset: 0x70
	[SerializeField]
	private TextMeshProUGUI addInfoText; //Field offset: 0x78
	[SerializeField]
	private TextMeshProUGUI lastLoginText; //Field offset: 0x80
	[SerializeField]
	[Space]
	private Toggle toggleObj; //Field offset: 0x88
	private Action _onButtonClick; //Field offset: 0x90
	[CompilerGenerated]
	private AccountUserPanelData <Data>k__BackingField; //Field offset: 0x98

	public private AccountUserPanelData Data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Selected
	{
		 get { } //Length: 196
	}

	public AccountUserPanel() { }

	[CompilerGenerated]
	public AccountUserPanelData get_Data() { }

	public bool get_Selected() { }

	public void OnButtonClick() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_Data(AccountUserPanelData value) { }

	public void SetState(bool state) { }

	public void Setup(AccountUserPanelData data) { }

}

