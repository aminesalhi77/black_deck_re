namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelCardSkins : DataRootModelBase, IDataModelCardSkins
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal bool <GetAttachedSkins>b__0(DataModelCardSkin skin) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public string skinId; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		[NullableContext(0)]
		internal bool <GetSkin>b__0(DataModelCardSkin skin) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10
		[Nullable(0)]
		public string skinId; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal bool <GetAttachedSkin>b__0(DataModelCardSkin skin) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal bool <GetSelectedSkinOnCard>b__0(DataModelCardSkin skin) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public string skinId; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		[NullableContext(0)]
		internal bool <GetAvailableCountBySkinId>b__0(DataModelCardSkin skin) { }

	}

	[JsonProperty("Skins")]
	internal List<DataModelCardSkin> skins; //Field offset: 0x10

	[JsonIgnore]
	private override IReadOnlyList<IDataModelCardSkin> BlackDeck.IDataModelCardSkins.CardSkins
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Skins")]
	public List<DataModelCardSkin> SkinsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelCardSkins() { }

	internal void AddSkin(string skinId) { }

	private override IDataModelCardSkin BlackDeck.IDataModelCardSkins.FindSkin(Func<IDataModelCardSkin, Boolean> predicate) { }

	private override IReadOnlyList<IDataModelCardSkin> BlackDeck.IDataModelCardSkins.get_CardSkins() { }

	private override IDataModelCardSkin BlackDeck.IDataModelCardSkins.GetAttachedSkin(string cardId, string skinId) { }

	private override IEnumerable<IDataModelCardSkin> BlackDeck.IDataModelCardSkins.GetAttachedSkins(string cardId) { }

	private override int BlackDeck.IDataModelCardSkins.GetAvailableCountBySkinId(string skinId) { }

	private override IDataModelCardSkin BlackDeck.IDataModelCardSkins.GetSelectedSkinOnCard(string cardId) { }

	internal DataModelCardSkin FindSkin(Func<DataModelCardSkin, Boolean> predicate) { }

	internal IEnumerable<DataModelCardSkin> FindSkins(Func<DataModelCardSkin, Boolean> predicate) { }

	public List<DataModelCardSkin> get_SkinsProto() { }

	internal DataModelCardSkin GetAttachedSkin(string cardId, string skinId) { }

	internal IEnumerable<DataModelCardSkin> GetAttachedSkins(string cardId) { }

	internal int GetAvailableCountBySkinId(string skinId) { }

	internal DataModelCardSkin GetSelectedSkinOnCard(string cardId) { }

	internal DataModelCardSkin GetSkin(string skinId) { }

	public void set_SkinsProto(List<DataModelCardSkin> value) { }

}

