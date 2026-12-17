namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelGods : DataRootModelBase, IDataModelGods
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Boolean>, Boolean> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <NewCardsCount>b__27_0(KeyValuePair<String, Boolean> c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <GetCard>b__0(DataModelCard c) { }

	}

	[JsonProperty("Cards")]
	public List<DataModelCard> Cards; //Field offset: 0x10
	[JsonProperty("Shards")]
	public Dictionary<String, Int32> Shards; //Field offset: 0x18
	[JsonProperty("AltarsMultipliers")]
	public Single[] AltarsMultipliers; //Field offset: 0x20
	[JsonProperty("NewFoundedCards")]
	public Dictionary<String, Boolean> NewFoundedCards; //Field offset: 0x28

	[JsonIgnore]
	[ProtoMember(5, Name = "AltarsMultipliers")]
	public Single[] AltarsMultipliersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelCard> BlackDeck.IDataModelGods.Cards
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Boolean> BlackDeck.IDataModelGods.NewFoundedCards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelGods.Shards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Cards")]
	public List<DataModelCard> CardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "NewFoundedCards")]
	public Dictionary<String, Boolean> NewFoundedCardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "Shards")]
	public Dictionary<String, Int32> ShardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelGods() { }

	private override IReadOnlyList<IDataModelCard> BlackDeck.IDataModelGods.get_Cards() { }

	private override IReadOnlyDictionary<String, Boolean> BlackDeck.IDataModelGods.get_NewFoundedCards() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataModelGods.get_Shards() { }

	public Single[] get_AltarsMultipliersProto() { }

	public List<DataModelCard> get_CardsProto() { }

	public Dictionary<String, Boolean> get_NewFoundedCardsProto() { }

	public Dictionary<String, Int32> get_ShardsProto() { }

	public override float GetAltarsMultiplier(CardPropertyMultiplierType multiplierType) { }

	public DataModelCard GetCard(string cardId) { }

	public override bool HasShard(string cardId, int amount) { }

	public override bool IsAnyNewCardByType(CardTypes cardType) { }

	public override bool IsNewCard(string cardId) { }

	public override int NewCardsCount() { }

	public void set_AltarsMultipliersProto(Single[] value) { }

	public void set_CardsProto(List<DataModelCard> value) { }

	public void set_NewFoundedCardsProto(Dictionary<String, Boolean> value) { }

	public void set_ShardsProto(Dictionary<String, Int32> value) { }

	public bool TrySpendShard(string cardId, CardTypes cardType, int amount, List<IDataEventBase> analytics, SourceData source) { }

}

