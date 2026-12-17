namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelDeck : DataModelBase, IDataModelDeck
{
	[CompilerGenerated]
	private sealed class <GetAllCardsIds>d__22 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(2)]
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public DataModelDeck <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<String> <>7__wrap1; //Field offset: 0x30

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetAllCardsIds>d__22(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private string <LeaderID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<String> <CardsIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DeckID>k__BackingField; //Field offset: 0x20

	[JsonIgnore]
	private override IReadOnlyList<String> BlackDeck.IDataModelDeck.CardsIds
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelDeck.DeckID
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelDeck.GetLeaderID
	{
		private get { } //Length: 8
	}

	[JsonProperty("CardsIds")]
	public internal List<String> CardsIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "CardsIds")]
	public List<String> CardsIdsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("DeckID")]
	public string DeckID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "DeckID")]
	public string DeckIDProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("LeaderID")]
	public internal string LeaderID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "LeaderID")]
	public string LeaderIDProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelDeck() { }

	public DataModelDeck(string leaderId, IReadOnlyList<String> cardsIDs, string deckID = null) { }

	public DataModelDeck(IDataModelDeck other) { }

	private override IReadOnlyList<String> BlackDeck.IDataModelDeck.get_CardsIds() { }

	private override string BlackDeck.IDataModelDeck.get_DeckID() { }

	private override string BlackDeck.IDataModelDeck.get_GetLeaderID() { }

	[CompilerGenerated]
	public List<String> get_CardsIds() { }

	public List<String> get_CardsIdsProto() { }

	[CompilerGenerated]
	public string get_DeckID() { }

	public string get_DeckIDProto() { }

	[CompilerGenerated]
	public string get_LeaderID() { }

	public string get_LeaderIDProto() { }

	[IteratorStateMachine(typeof(<GetAllCardsIds>d__22))]
	public IEnumerable<String> GetAllCardsIds() { }

	[CompilerGenerated]
	internal void set_CardsIds(List<String> value) { }

	public void set_CardsIdsProto(List<String> value) { }

	[CompilerGenerated]
	public void set_DeckID(string value) { }

	public void set_DeckIDProto(string value) { }

	[CompilerGenerated]
	internal void set_LeaderID(string value) { }

	public void set_LeaderIDProto(string value) { }

	public void UpdateModelDeck(string leaderId, IReadOnlyList<String> cardsIDs, string deckID = null) { }

}

