namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AccountLoginWindow : BaseWindowWithData<AccountLoginWindowData>
{
	[Header("Controller")]
	[SerializeField]
	private GameObject[] buttonsProviders; //Field offset: 0x120
	[SerializeField]
	private TextMeshProUGUI[] textsButtonsProviders; //Field offset: 0x128

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AccountLoginWindow() { }

	public virtual WindowType get_WindowType() { }

	public void OnButtonClick(int index) { }

	public void OnButtonClickCancel() { }

	protected virtual void OnOpen() { }

	public virtual void SetOrderCanvases(int order) { }

}

