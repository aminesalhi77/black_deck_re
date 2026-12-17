namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AccountSelectionWindowData : WindowData
{
	[CompilerGenerated]
	private readonly string <LocalizationLabelKey>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<AccountUserPanelData> <UserPanelsData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Action<AccountUserPanelData, AccountUserPanelData> <OnConfirmButtonClick>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Action<AccountUserPanelData> <OnCancelButtonClick>k__BackingField; //Field offset: 0x28

	public string LocalizationLabelKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Action<AccountUserPanelData> OnCancelButtonClick
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Action<AccountUserPanelData, AccountUserPanelData> OnConfirmButtonClick
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public List<AccountUserPanelData> UserPanelsData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AccountSelectionWindowData(string localizationLabelKey, List<AccountUserPanelData> userPanelsData, Action<AccountUserPanelData, AccountUserPanelData> onConfirmButtonClick, Action<AccountUserPanelData> onCancelButtonClick = null) { }

	[CompilerGenerated]
	public string get_LocalizationLabelKey() { }

	[CompilerGenerated]
	public Action<AccountUserPanelData> get_OnCancelButtonClick() { }

	[CompilerGenerated]
	public Action<AccountUserPanelData, AccountUserPanelData> get_OnConfirmButtonClick() { }

	[CompilerGenerated]
	public List<AccountUserPanelData> get_UserPanelsData() { }

}

