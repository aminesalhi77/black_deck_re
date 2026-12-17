namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigLiveOpsGroup : IConfigLiveOpsGroup
{
	[SerializeField]
	internal string groupId; //Field offset: 0x10
	[SerializeField]
	internal string groupPanelTag; //Field offset: 0x18
	[SerializeField]
	internal string backgroundImage; //Field offset: 0x20
	[SerializeField]
	internal string tabButtonImage; //Field offset: 0x28
	[SerializeField]
	internal string eventButtonImage; //Field offset: 0x30
	[SerializeField]
	internal int priority; //Field offset: 0x38
	[SerializeField]
	internal bool needShowSingleButton; //Field offset: 0x3C
	[SerializeField]
	internal List<LiveOpsEventType> blockAlertsTypes; //Field offset: 0x40

	public override string BackgroundImage
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<LiveOpsEventType> BlockAlertsTypes
	{
		 get { } //Length: 8
	}

	public override string GroupId
	{
		 get { } //Length: 8
	}

	public override string GroupPanelTag
	{
		 get { } //Length: 8
	}

	public override string IconName
	{
		 get { } //Length: 8
	}

	public override bool NeedShowSingleButton
	{
		 get { } //Length: 8
	}

	public override int Priority
	{
		 get { } //Length: 8
	}

	public override string TabButtonImage
	{
		 get { } //Length: 8
	}

	public ConfigLiveOpsGroup(string groupId, string groupPanelTag, string backgroundImage, string tabButtonImage, string eventButtonImage, int priority, bool needShowSingleButton, List<LiveOpsEventType> blockAlertsTypes) { }

	public override string get_BackgroundImage() { }

	public override IReadOnlyList<LiveOpsEventType> get_BlockAlertsTypes() { }

	public override string get_GroupId() { }

	public override string get_GroupPanelTag() { }

	public override string get_IconName() { }

	public override bool get_NeedShowSingleButton() { }

	public override int get_Priority() { }

	public override string get_TabButtonImage() { }

}

