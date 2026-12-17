namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AccountAlertWindowData : WindowData
{
	[CompilerGenerated]
	private readonly AccountUserPanelData <UserPanelData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action <OnConfirmButtonClick>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Action <OnCancelButtonClick>k__BackingField; //Field offset: 0x20

	public Action OnCancelButtonClick
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Action OnConfirmButtonClick
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AccountUserPanelData UserPanelData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AccountAlertWindowData(AccountUserPanelData userPanelData, Action onConfirmButtonClick, Action onCancelButtonClick = null) { }

	[CompilerGenerated]
	public Action get_OnCancelButtonClick() { }

	[CompilerGenerated]
	public Action get_OnConfirmButtonClick() { }

	[CompilerGenerated]
	public AccountUserPanelData get_UserPanelData() { }

}

