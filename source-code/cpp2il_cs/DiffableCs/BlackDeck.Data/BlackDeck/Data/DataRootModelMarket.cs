namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelMarket : DataRootModelBase, IDataModelMarket
{
	[JsonProperty("RefreshTime")]
	public ObscuredLong RefreshTime; //Field offset: 0x10
	[JsonProperty("Slots")]
	public List<DataModelMarketSlot> Slots; //Field offset: 0x38
	[JsonProperty("BuyCap")]
	public Dictionary<String, Int32> BuyCap; //Field offset: 0x40
	[JsonProperty("Refreshed")]
	public ObscuredBool Refreshed; //Field offset: 0x48

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelMarket.GetBuyCap
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override DateTime BlackDeck.IDataModelMarket.GetRefreshTime
	{
		private get { } //Length: 68
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelMarket.Refreshed
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelMarketSlot> BlackDeck.IDataModelMarket.Slots
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "BuyCap")]
	public Dictionary<String, Int32> BuyCapProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "Refreshed")]
	public bool RefreshedProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "RefreshTime")]
	public long RefreshTimeProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "Slots")]
	public List<DataModelMarketSlot> SlotsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelMarket() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelMarket.get_GetBuyCap() { }

	private override DateTime BlackDeck.IDataModelMarket.get_GetRefreshTime() { }

	private override bool BlackDeck.IDataModelMarket.get_Refreshed() { }

	private override IReadOnlyList<IDataModelMarketSlot> BlackDeck.IDataModelMarket.get_Slots() { }

	public Dictionary<String, Int32> get_BuyCapProto() { }

	public bool get_RefreshedProto() { }

	public long get_RefreshTimeProto() { }

	public List<DataModelMarketSlot> get_SlotsProto() { }

	public void set_BuyCapProto(Dictionary<String, Int32> value) { }

	public void set_RefreshedProto(bool value) { }

	public void set_RefreshTimeProto(long value) { }

	public void set_SlotsProto(List<DataModelMarketSlot> value) { }

}

