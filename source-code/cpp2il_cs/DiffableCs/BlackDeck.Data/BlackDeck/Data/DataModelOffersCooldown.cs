namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataModelOffersCooldown : DataModelBase, IDataOffersStateCooldown
{
	[CompilerGenerated]
	private ObscuredLong <unlocks>k__BackingField; //Field offset: 0x10

	[JsonIgnore]
	private override DateTime BlackDeck.IDataOffersStateCooldown.Unlocks
	{
		private get { } //Length: 68
	}

	[JsonProperty("unlocks")]
	public internal ObscuredLong unlocks
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "unlocks")]
	public long unlocksProto
	{
		 get { } //Length: 48
		 set { } //Length: 1428
	}

	[JsonConstructor]
	public DataModelOffersCooldown() { }

	public DataModelOffersCooldown(long rawTicks) { }

	private override DateTime BlackDeck.IDataOffersStateCooldown.get_Unlocks() { }

	[CompilerGenerated]
	public ObscuredLong get_unlocks() { }

	public long get_unlocksProto() { }

	[CompilerGenerated]
	internal void set_unlocks(ObscuredLong value) { }

	public void set_unlocksProto(long value) { }

}

