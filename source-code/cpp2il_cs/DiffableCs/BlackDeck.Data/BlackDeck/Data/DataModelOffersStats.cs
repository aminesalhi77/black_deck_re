namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataModelOffersStats : DataModelBase, IDataOffersStateStats
{
	[CompilerGenerated]
	private ObscuredInt <missed>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredInt <bought>k__BackingField; //Field offset: 0x24

	[JsonIgnore]
	private override int BlackDeck.IDataOffersStateStats.Bought
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataOffersStateStats.Missed
	{
		private get { } //Length: 48
	}

	[JsonProperty("bought")]
	public private ObscuredInt bought
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "bought")]
	public int boughtProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonProperty("missed")]
	public private ObscuredInt missed
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "missed")]
	public int missedProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelOffersStats() { }

	public DataModelOffersStats(int bought, int missed) { }

	private override int BlackDeck.IDataOffersStateStats.get_Bought() { }

	private override int BlackDeck.IDataOffersStateStats.get_Missed() { }

	[CompilerGenerated]
	public ObscuredInt get_bought() { }

	public int get_boughtProto() { }

	[CompilerGenerated]
	public ObscuredInt get_missed() { }

	public int get_missedProto() { }

	[CompilerGenerated]
	private void set_bought(ObscuredInt value) { }

	public void set_boughtProto(int value) { }

	[CompilerGenerated]
	private void set_missed(ObscuredInt value) { }

	public void set_missedProto(int value) { }

}

