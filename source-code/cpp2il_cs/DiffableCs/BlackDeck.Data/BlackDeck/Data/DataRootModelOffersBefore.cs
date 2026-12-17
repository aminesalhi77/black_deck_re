namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelOffersBefore : DataRootModelBase
{
	[CompilerGenerated]
	private List<String> <Segments>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DataModelOffersStateBefore <OffersState>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <MultiSelectAttackTypeIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <MultiSelectFactionIndex>k__BackingField; //Field offset: 0x24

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

	[JsonProperty("OffersState")]
	public internal DataModelOffersStateBefore OffersState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "OffersState")]
	public DataModelOffersStateBefore OffersStateProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("Segments")]
	public internal List<String> Segments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Segments")]
	public List<String> SegmentsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelOffersBefore() { }

	[CompilerGenerated]
	public int get_MultiSelectAttackTypeIndex() { }

	public int get_MultiSelectAttackTypeIndexProto() { }

	[CompilerGenerated]
	public int get_MultiSelectFactionIndex() { }

	public int get_MultiSelectFactionIndexProto() { }

	[CompilerGenerated]
	public DataModelOffersStateBefore get_OffersState() { }

	public DataModelOffersStateBefore get_OffersStateProto() { }

	[CompilerGenerated]
	public List<String> get_Segments() { }

	public List<String> get_SegmentsProto() { }

	[CompilerGenerated]
	internal void set_MultiSelectAttackTypeIndex(int value) { }

	public void set_MultiSelectAttackTypeIndexProto(int value) { }

	[CompilerGenerated]
	internal void set_MultiSelectFactionIndex(int value) { }

	public void set_MultiSelectFactionIndexProto(int value) { }

	[CompilerGenerated]
	internal void set_OffersState(DataModelOffersStateBefore value) { }

	public void set_OffersStateProto(DataModelOffersStateBefore value) { }

	[CompilerGenerated]
	internal void set_Segments(List<String> value) { }

	public void set_SegmentsProto(List<String> value) { }

}

