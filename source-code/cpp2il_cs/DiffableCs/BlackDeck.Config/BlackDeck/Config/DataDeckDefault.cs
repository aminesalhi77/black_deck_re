namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal struct DataDeckDefault : IDataDeckDefault
{
	[SerializeField]
	internal string deckId; //Field offset: 0x0
	[SerializeField]
	internal List<String> startCards; //Field offset: 0x8
	[SerializeField]
	internal string leaderId; //Field offset: 0x10

	private override string BlackDeck.IDataDeckDefault.DeckId
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IDataDeckDefault.LeaderId
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<String> BlackDeck.IDataDeckDefault.StartCards
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IDataDeckDefault.get_DeckId() { }

	private override string BlackDeck.IDataDeckDefault.get_LeaderId() { }

	private override IReadOnlyList<String> BlackDeck.IDataDeckDefault.get_StartCards() { }

}

