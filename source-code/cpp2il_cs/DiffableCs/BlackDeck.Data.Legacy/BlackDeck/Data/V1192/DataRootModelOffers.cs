namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelOffers
{
	[CompilerGenerated]
	private List<String> <Segments>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DataModelOffersState <OffersState>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <MultiSelectAttackTypeIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <MultiSelectFactionIndex>k__BackingField; //Field offset: 0x24

	[JsonProperty("MultiSelectAttackTypeIndex")]
	public private int MultiSelectAttackTypeIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("MultiSelectFactionIndex")]
	public private int MultiSelectFactionIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("OffersState")]
	public private DataModelOffersState OffersState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Segments")]
	public private List<String> Segments
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataRootModelOffers() { }

	public DataRootModelOffers(IEnumerable<String> segments, DataModelOffersState offersState, int multiSelectFactionIndex, int multiSelectAttackTypeIndex) { }

	[CompilerGenerated]
	public int get_MultiSelectAttackTypeIndex() { }

	[CompilerGenerated]
	public int get_MultiSelectFactionIndex() { }

	[CompilerGenerated]
	public DataModelOffersState get_OffersState() { }

	[CompilerGenerated]
	public List<String> get_Segments() { }

	[CompilerGenerated]
	private void set_MultiSelectAttackTypeIndex(int value) { }

	[CompilerGenerated]
	private void set_MultiSelectFactionIndex(int value) { }

	[CompilerGenerated]
	private void set_OffersState(DataModelOffersState value) { }

	[CompilerGenerated]
	private void set_Segments(List<String> value) { }

}

