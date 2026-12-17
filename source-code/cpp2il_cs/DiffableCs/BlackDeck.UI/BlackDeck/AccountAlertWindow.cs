namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AccountAlertWindow : BaseWindowWithData<AccountAlertWindowData>
{
	private const string Localization = "PopUps.Account.Alert."; //Field offset: 0x0
	[SerializeField]
	private AccountUserPanel userPanel; //Field offset: 0x120
	private Action _onCancelButtonClick; //Field offset: 0x128
	private Action _onConfirmButtonClick; //Field offset: 0x130

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AccountAlertWindow() { }

	protected virtual void AfterClose() { }

	public virtual WindowType get_WindowType() { }

	public void OnCancelButtonClick() { }

	public void OnConfirmButtonClick() { }

	protected virtual void OnOpen() { }

	public virtual void SetOrderCanvases(int order) { }

}

