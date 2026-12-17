namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MissionConfig", menuName = "ScriptableObject/Missions/MissionConfig", order = 101)]
[Nullable(0)]
[NullableContext(1)]
internal class MissionConfig : BaseConfig, IConfigMission
{
	[Header("Mission ID")]
	[SerializeField]
	internal string id; //Field offset: 0x18
	[SerializeField]
	internal int index; //Field offset: 0x20
	[SerializeField]
	[Space]
	internal string title; //Field offset: 0x28
	[SerializeField]
	internal string icon; //Field offset: 0x30
	[SerializeField]
	internal int tier; //Field offset: 0x38
	[SerializeField]
	internal string go; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[SerializeField]
	internal List<String> eventsId; //Field offset: 0x48
	[Header("Mission Data")]
	[SerializeField]
	internal MissionType missionType; //Field offset: 0x50
	[SerializeField]
	internal MissionTrigger trigger; //Field offset: 0x54
	[SerializeField]
	internal List<MissionConditionConfig> conditions; //Field offset: 0x58
	[SerializeField]
	public int rank; //Field offset: 0x60
	[SerializeField]
	internal string group; //Field offset: 0x68
	[SerializeField]
	internal bool countable; //Field offset: 0x70
	[SerializeField]
	internal int blockerMissionIndex; //Field offset: 0x74
	[SerializeField]
	[Space]
	internal int targetValue; //Field offset: 0x78
	[SerializeField]
	internal List<DataLootConfig> loot; //Field offset: 0x80

	private override int BlackDeck.IConfigMission.BlockerMissionIndex
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigMissionCondition> BlackDeck.IConfigMission.Conditions
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigMission.Countable
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<String> BlackDeck.IConfigMission.EventsId
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMission.Go
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMission.Group
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMission.Icon
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMission.Id
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMission.Index
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigMission.Loot
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMission.Rank
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMission.TargetValue
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigMission.Tier
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigMission.Title
	{
		private get { } //Length: 8
	}

	private override MissionTrigger BlackDeck.IConfigMission.Trigger
	{
		private get { } //Length: 8
	}

	private override MissionType BlackDeck.IConfigMission.Type
	{
		private get { } //Length: 8
	}

	public MissionConfig() { }

	private override int BlackDeck.IConfigMission.get_BlockerMissionIndex() { }

	private override IReadOnlyList<IConfigMissionCondition> BlackDeck.IConfigMission.get_Conditions() { }

	private override bool BlackDeck.IConfigMission.get_Countable() { }

	private override IReadOnlyList<String> BlackDeck.IConfigMission.get_EventsId() { }

	private override string BlackDeck.IConfigMission.get_Go() { }

	private override string BlackDeck.IConfigMission.get_Group() { }

	private override string BlackDeck.IConfigMission.get_Icon() { }

	private override string BlackDeck.IConfigMission.get_Id() { }

	private override int BlackDeck.IConfigMission.get_Index() { }

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigMission.get_Loot() { }

	private override int BlackDeck.IConfigMission.get_Rank() { }

	private override int BlackDeck.IConfigMission.get_TargetValue() { }

	private override int BlackDeck.IConfigMission.get_Tier() { }

	private override string BlackDeck.IConfigMission.get_Title() { }

	private override MissionTrigger BlackDeck.IConfigMission.get_Trigger() { }

	private override MissionType BlackDeck.IConfigMission.get_Type() { }

	private bool CheckCondition(MissionConditionConfig conditionConfig, DataMissionConditions checkConditions) { }

	public override bool IsMatch(MissionTrigger checkTrigger, DataMissionConditions checkConditions) { }

}

