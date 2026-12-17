namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataRootModelOffers : DataRootModelBase, IDataModelOffers
{
	[CompilerGenerated]
	private int <MultiSelectAttackTypeIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <MultiSelectFactionIndex>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <ShowOffersCount>k__BackingField; //Field offset: 0x18

	[JsonIgnore]
	private override int BlackDeck.IDataModelOffers.MultiSelectAttackTypeIndex
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelOffers.MultiSelectFactionIndex
	{
		private get { } //Length: 8
	}

	[JsonProperty("MultiSelectAttackTypeIndex")]
	public internal int MultiSelectAttackTypeIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "MultiSelectAttackTypeIndex")]
	public int MultiSelectAttackTypeIndexProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("MultiSelectFactionIndex")]
	public internal int MultiSelectFactionIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "MultiSelectFactionIndex")]
	public int MultiSelectFactionIndexProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("ShowOffersCount")]
	public internal int ShowOffersCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "ShowOffersCount")]
	public int ShowOffersCountProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelOffers() { }

	private override int BlackDeck.IDataModelOffers.get_MultiSelectAttackTypeIndex() { }

	private override int BlackDeck.IDataModelOffers.get_MultiSelectFactionIndex() { }

	[CompilerGenerated]
	public int get_MultiSelectAttackTypeIndex() { }

	public int get_MultiSelectAttackTypeIndexProto() { }

	[CompilerGenerated]
	public int get_MultiSelectFactionIndex() { }

	public int get_MultiSelectFactionIndexProto() { }

	[CompilerGenerated]
	public int get_ShowOffersCount() { }

	public int get_ShowOffersCountProto() { }

	[CompilerGenerated]
	internal void set_MultiSelectAttackTypeIndex(int value) { }

	public void set_MultiSelectAttackTypeIndexProto(int value) { }

	[CompilerGenerated]
	internal void set_MultiSelectFactionIndex(int value) { }

	public void set_MultiSelectFactionIndexProto(int value) { }

	[CompilerGenerated]
	internal void set_ShowOffersCount(int value) { }

	public void set_ShowOffersCountProto(int value) { }

}

