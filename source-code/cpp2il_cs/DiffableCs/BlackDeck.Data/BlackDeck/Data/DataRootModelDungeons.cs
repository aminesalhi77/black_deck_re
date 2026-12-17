namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelDungeons : DataRootModelBase, IDataModelDungeons
{
	[JsonProperty("Progress")]
	public Dictionary<String, DataModelProgressDungeon> Progress; //Field offset: 0x10
	[JsonProperty("LastDungeonsEpisodeEntered")]
	public int LastDungeonsEpisodeEntered; //Field offset: 0x18
	[JsonProperty("LastDungeonsLevelEntered")]
	public int LastDungeonsLevelEntered; //Field offset: 0x1C
	[JsonProperty("IsAlertDungeonsAllEnergy")]
	public bool IsAlertDungeonsAllEnergy; //Field offset: 0x20
	[JsonProperty("IsAlertDungeonsFactionEnergy")]
	public bool IsAlertDungeonsFactionEnergy; //Field offset: 0x21

	[JsonIgnore]
	private override bool BlackDeck.IDataModelDungeons.IsAlertDungeonsAllEnergy
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelDungeons.IsAlertDungeonsFactionEnergy
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelDungeons.LastDungeonsEpisodeEntered
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelDungeons.LastDungeonsLevelEntered
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "IsAlertDungeonsAllEnergy")]
	public bool IsAlertDungeonsAllEnergyProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "IsAlertDungeonsFactionEnergy")]
	public bool IsAlertDungeonsFactionEnergyProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "LastDungeonsEpisodeEntered")]
	public int LastDungeonsEpisodeEnteredProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "LastDungeonsLevelEntered")]
	public int LastDungeonsLevelEnteredProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Progress")]
	public Dictionary<String, DataModelProgressDungeon> ProgressProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelDungeons(bool isAlertDungeonsAllEnergy, bool isAlertDungeonsFactionEnergy) { }

	[JsonConstructor]
	public DataRootModelDungeons() { }

	private override bool BlackDeck.IDataModelDungeons.get_IsAlertDungeonsAllEnergy() { }

	private override bool BlackDeck.IDataModelDungeons.get_IsAlertDungeonsFactionEnergy() { }

	private override int BlackDeck.IDataModelDungeons.get_LastDungeonsEpisodeEntered() { }

	private override int BlackDeck.IDataModelDungeons.get_LastDungeonsLevelEntered() { }

	private override IDataModelProgressDungeon BlackDeck.IDataModelDungeons.GetProgress(string id) { }

	public bool get_IsAlertDungeonsAllEnergyProto() { }

	public bool get_IsAlertDungeonsFactionEnergyProto() { }

	public int get_LastDungeonsEpisodeEnteredProto() { }

	public int get_LastDungeonsLevelEnteredProto() { }

	public Dictionary<String, DataModelProgressDungeon> get_ProgressProto() { }

	public void set_IsAlertDungeonsAllEnergyProto(bool value) { }

	public void set_IsAlertDungeonsFactionEnergyProto(bool value) { }

	public void set_LastDungeonsEpisodeEnteredProto(int value) { }

	public void set_LastDungeonsLevelEnteredProto(int value) { }

	public void set_ProgressProto(Dictionary<String, DataModelProgressDungeon> value) { }

}

