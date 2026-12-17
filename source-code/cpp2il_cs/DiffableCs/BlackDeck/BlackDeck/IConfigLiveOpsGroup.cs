namespace BlackDeck;

[NullableContext(1)]
public interface IConfigLiveOpsGroup
{

	public string BackgroundImage
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<LiveOpsEventType> BlockAlertsTypes
	{
		 get { } //Length: 0
	}

	public string GroupId
	{
		 get { } //Length: 0
	}

	public string GroupPanelTag
	{
		 get { } //Length: 0
	}

	public string IconName
	{
		 get { } //Length: 0
	}

	public bool NeedShowSingleButton
	{
		 get { } //Length: 0
	}

	public int Priority
	{
		 get { } //Length: 0
	}

	public string TabButtonImage
	{
		 get { } //Length: 0
	}

	public string get_BackgroundImage() { }

	public IReadOnlyList<LiveOpsEventType> get_BlockAlertsTypes() { }

	public string get_GroupId() { }

	public string get_GroupPanelTag() { }

	public string get_IconName() { }

	public bool get_NeedShowSingleButton() { }

	public int get_Priority() { }

	public string get_TabButtonImage() { }

}

