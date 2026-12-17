namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ConfirmNamePopup : BaseWindowWithData<ConfirmNamePopupData>, ITopPanelWindow
{
	private const string CONFIRM_FORMAT = "{0} <sprite name=Gem> {1}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text confirmButtonText; //Field offset: 0x120
	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x128
	[SerializeField]
	[Space]
	private InputPanel nameInputPanel; //Field offset: 0x130
	[SerializeField]
	private TMP_Text nameMinCharactersText; //Field offset: 0x138
	[SerializeField]
	private GameObject nameCharactersLeftState; //Field offset: 0x140
	[SerializeField]
	private GameObject confirmButtonActiveState; //Field offset: 0x148
	[SerializeField]
	private GameObject confirmButtonDisabledState; //Field offset: 0x150

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ConfirmNamePopup() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public void OnCancelClicked() { }

	public void OnConfirmClicked() { }

	private char OnGuildNameValidate(string input, int charIndex, char addedChar) { }

	private void OnNameInputChanged() { }

	protected virtual void OnOpen() { }

	public void OnSelectionChange(string value) { }

	protected virtual void ResetWindow() { }

}

