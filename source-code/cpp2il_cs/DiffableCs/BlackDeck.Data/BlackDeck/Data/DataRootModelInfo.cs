namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelInfo : DataRootModelBase, IDataModelInfo
{
	[JsonProperty("bn")]
	public Dictionary<Int32, Int32> BuildNumber; //Field offset: 0x10
	[JsonProperty("AvailableAvatars")]
	public List<ObscuredInt> AvailableAvatars; //Field offset: 0x18
	[JsonProperty("AlertsCounter")]
	public Dictionary<AlertType, ObscuredInt> AlertsCounter; //Field offset: 0x20
	[JsonProperty("RateStatus")]
	public int RateStatus; //Field offset: 0x28
	[JsonProperty("IsShowArenaAlertFreeRefresh")]
	public bool IsShowArenaAlertFreeRefresh; //Field offset: 0x2C
	[JsonProperty("LastEnvironment")]
	public BackendType LastEnvironment; //Field offset: 0x30

	[JsonIgnore]
	[ProtoMember(16, Name = "AlertsCounter")]
	public IDictionary<Int32, Int32> AlertsCounterProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(15, Name = "AvailableAvatars")]
	public IList<Int32> AvailableAvatarsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelInfo.IsShowArenaAlertFreeRefresh
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelInfo.RateStatus
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "BuildNumber")]
	public Dictionary<Int32, Int32> BuildNumberProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "IsShowArenaAlertFreeRefresh")]
	public bool IsShowArenaAlertFreeRefreshProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(19, Name = "LastEnvironment")]
	public int LastEnvironmentProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(17, Name = "RateStatus")]
	public int RateStatusProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelInfo() { }

	private override bool BlackDeck.IDataModelInfo.get_IsShowArenaAlertFreeRefresh() { }

	private override int BlackDeck.IDataModelInfo.get_RateStatus() { }

	private override int BlackDeck.IDataModelInfo.GetAlertCounter(AlertType alertType) { }

	public IDictionary<Int32, Int32> get_AlertsCounterProto() { }

	public IList<Int32> get_AvailableAvatarsProto() { }

	public Dictionary<Int32, Int32> get_BuildNumberProto() { }

	public bool get_IsShowArenaAlertFreeRefreshProto() { }

	public int get_LastEnvironmentProto() { }

	public int get_RateStatusProto() { }

	public void set_AlertsCounterProto(IDictionary<Int32, Int32> value) { }

	public void set_AvailableAvatarsProto(IList<Int32> value) { }

	public void set_BuildNumberProto(Dictionary<Int32, Int32> value) { }

	public void set_IsShowArenaAlertFreeRefreshProto(bool value) { }

	public void set_LastEnvironmentProto(int value) { }

	public void set_RateStatusProto(int value) { }

}

