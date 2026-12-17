namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class AccountSelectionWindow : BaseWindowWithData<AccountSelectionWindowData>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public AccountUserPanel panel; //Field offset: 0x10
		[Nullable(0)]
		public AccountSelectionWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <OnOpen>b__0() { }

	}

	private const string Localization = "PopUps.Account.Selection."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TextMeshProUGUI textLabel; //Field offset: 0x120
	[SerializeField]
	[Space]
	private Transform topContent; //Field offset: 0x128
	[SerializeField]
	private Transform botContent; //Field offset: 0x130
	private readonly List<AccountUserPanel> userPanels; //Field offset: 0x138
	private Action<AccountUserPanelData> _onCancelButtonClick; //Field offset: 0x140
	private Action<AccountUserPanelData, AccountUserPanelData> _onConfirmButtonClick; //Field offset: 0x148

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AccountSelectionWindow() { }

	protected virtual void AfterClose() { }

	public virtual WindowType get_WindowType() { }

	public void OnCancelButtonClick() { }

	public void OnConfirmButtonClick() { }

	protected virtual void OnOpen() { }

	private void OnPanelClick() { }

	public virtual void SetOrderCanvases(int order) { }

}

