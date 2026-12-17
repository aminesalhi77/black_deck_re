namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(2)]
[ProtoContract]
public sealed class DataModelOfferTrigger : DataModelBase, IDataOffersStateTriggers
{
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ObscuredLong <trigger>k__BackingField; //Field offset: 0x18

	[JsonIgnore]
	private override string BlackDeck.IDataOffersStateTriggers.Id
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override DateTime BlackDeck.IDataOffersStateTriggers.Trigger
	{
		private get { } //Length: 72
	}

	[JsonProperty("Id")]
	public private string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(1)]
	[ProtoMember(1, Name = "id")]
	public string idProto
	{
		[NullableContext(1)]
		 get { } //Length: 8
		[NullableContext(1)]
		 set { } //Length: 8
	}

	[JsonProperty("trigger")]
	public private ObscuredLong trigger
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		private set { } //Length: 24
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "trigger")]
	public long triggerProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonConstructor]
	public DataModelOfferTrigger() { }

	[NullableContext(1)]
	public DataModelOfferTrigger(string id, long ticks) { }

	private override string BlackDeck.IDataOffersStateTriggers.get_Id() { }

	private override DateTime BlackDeck.IDataOffersStateTriggers.get_Trigger() { }

	[CompilerGenerated]
	public string get_id() { }

	[NullableContext(1)]
	public string get_idProto() { }

	[CompilerGenerated]
	public ObscuredLong get_trigger() { }

	public long get_triggerProto() { }

	[CompilerGenerated]
	private void set_id(string value) { }

	[NullableContext(1)]
	public void set_idProto(string value) { }

	[CompilerGenerated]
	private void set_trigger(ObscuredLong value) { }

	public void set_triggerProto(long value) { }

}

