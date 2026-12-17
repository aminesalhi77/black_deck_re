namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelFuse : DataRootModelBase, IDataModelFuse
{
	[JsonProperty("ShowedAlerts")]
	public List<String> idShowedAlerts; //Field offset: 0x10
	[JsonProperty("FuseLimit")]
	public Dictionary<String, ObscuredInt> FuseLimit; //Field offset: 0x18
	[JsonProperty("Fuses")]
	public Dictionary<String, DataModelFuseElement> Fuses; //Field offset: 0x20
	[JsonProperty("ActiveFuses")]
	public List<String> ActiveFuses; //Field offset: 0x28

	[JsonIgnore]
	[ProtoMember(4, Name = "ActiveFuses")]
	public List<String> ActiveFusesProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[JsonIgnore]
	private override IReadOnlyList<String> BlackDeck.IDataModelFuse.ActiveFuses
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<String> BlackDeck.IDataModelFuse.IdShowedAlerts
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "FuseLimit")]
	public IDictionary<String, Int32> FuseLimitProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Fuses")]
	public IDictionary<String, DataModelFuseElement> FusesProto
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "idShowedAlerts")]
	public List<String> idShowedAlertsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelFuse() { }

	private override IReadOnlyList<String> BlackDeck.IDataModelFuse.get_ActiveFuses() { }

	private override IReadOnlyList<String> BlackDeck.IDataModelFuse.get_IdShowedAlerts() { }

	public List<String> get_ActiveFusesProto() { }

	public IDictionary<String, Int32> get_FuseLimitProto() { }

	public IDictionary<String, DataModelFuseElement> get_FusesProto() { }

	public List<String> get_idShowedAlertsProto() { }

	public override int GetLimit(string fuseId) { }

	public override string GetSelectedCardId(string fuseId, int slotIndex) { }

	public override bool IsAlertShowed(string id) { }

	public override bool IsCardIdSelected(string fuseId, string cardId) { }

	public override bool IsCardsInFuse(string cardId) { }

	public void set_ActiveFusesProto(List<String> value) { }

	public void set_FuseLimitProto(IDictionary<String, Int32> value) { }

	public void set_FusesProto(IDictionary<String, DataModelFuseElement> value) { }

	public void set_idShowedAlertsProto(List<String> value) { }

}

