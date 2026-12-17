namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataOffersStateWeight : DataModelBase, IDataOffersStateWeight
{
	[CompilerGenerated]
	private ObscuredFloat <weight>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredLong <triggerDate>k__BackingField; //Field offset: 0x28

	[JsonIgnore]
	private override DateTime BlackDeck.IDataOffersStateWeight.TriggerDate
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override float BlackDeck.IDataOffersStateWeight.Weight
	{
		private get { } //Length: 48
	}

	[JsonProperty("s")]
	public private ObscuredLong triggerDate
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		private set { } //Length: 24
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "triggerDate")]
	public long triggerDateProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonProperty("w")]
	public private ObscuredFloat weight
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "weight")]
	public float weightProto
	{
		 get { } //Length: 48
		 set { } //Length: 60
	}

	[JsonConstructor]
	public DataOffersStateWeight() { }

	public DataOffersStateWeight(float weight, long triggerTicks) { }

	private override DateTime BlackDeck.IDataOffersStateWeight.get_TriggerDate() { }

	private override float BlackDeck.IDataOffersStateWeight.get_Weight() { }

	[CompilerGenerated]
	public ObscuredLong get_triggerDate() { }

	public long get_triggerDateProto() { }

	[CompilerGenerated]
	public ObscuredFloat get_weight() { }

	public float get_weightProto() { }

	[CompilerGenerated]
	private void set_triggerDate(ObscuredLong value) { }

	public void set_triggerDateProto(long value) { }

	[CompilerGenerated]
	private void set_weight(ObscuredFloat value) { }

	public void set_weightProto(float value) { }

}

