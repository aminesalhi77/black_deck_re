namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsTabItem
{
	[CompilerGenerated]
	private readonly LiveOpsPanelButton <Button>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LiveOpsBasePanel <Panel>k__BackingField; //Field offset: 0x18
	private readonly IConfigLiveOpsGroup _groupConfig; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	public string BackgroundImage
	{
		 get { } //Length: 164
	}

	public LiveOpsPanelButton Button
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsActive
	{
		 get { } //Length: 8
	}

	public bool NeedShowSingleButton
	{
		 get { } //Length: 164
	}

	public LiveOpsBasePanel Panel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Priority
	{
		 get { } //Length: 164
	}

	public string TabId
	{
		 get { } //Length: 160
	}

	public LiveOpsTabItem(IConfigLiveOpsGroup groupConfig, LiveOpsPanelButton panelButton, LiveOpsBasePanel panel) { }

	public Tab CreateTab() { }

	public string get_BackgroundImage() { }

	[CompilerGenerated]
	public LiveOpsPanelButton get_Button() { }

	public bool get_IsActive() { }

	public bool get_NeedShowSingleButton() { }

	[CompilerGenerated]
	public LiveOpsBasePanel get_Panel() { }

	public int get_Priority() { }

	public string get_TabId() { }

	public void SetActive(bool state) { }

}

