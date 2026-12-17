namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureGods : IFeature
{

	public event Action<IDeckCard> OnCardChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnCardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnShardsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IEnumerable<IDeckCard> Altars
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDeckCard> Cards
	{
		 get { } //Length: 0
	}

	public IEnumerable<IDeckCard> Gods
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardChanged(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public void add_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnShardsChanged(Action value) { }

	public bool CheckAlreadyAttacked() { }

	public bool CheckLevelUpPrice(IDeckCard deckCard) { }

	public bool CheckPromotePrice(IDeckCard deckCard) { }

	public IEnumerable<IDeckCard> get_Altars() { }

	public IReadOnlyList<IDeckCard> get_Cards() { }

	public IEnumerable<IDeckCard> get_Gods() { }

	public IConfigCard GetCardConfigFromShardId(string shardId, bool isGod) { }

	public string GetCardSpriteStatic(string cardImage) { }

	public int GetGodsDeckBuilderAlerts() { }

	public int GetLevelUpPrice(IDeckCard deckCard) { }

	public int GetLevelUpReward(IDeckCard deckCard) { }

	public string GetNotCollectedText(string cardName, string cardImage, bool isGod) { }

	public int GetPromoteAbilityLevel(IDeckCard deckCard, AbilitySlot slot) { }

	public int GetPromotePrice(IDeckCard deckCard) { }

	public int GetPromoteReward(IDeckCard deckCard) { }

	public int GetPromoteStrength(IDeckCard deckCard) { }

	public int GetShardCount(string cardName) { }

	public string GetShardNameText(string cardImage, bool isGod) { }

	public int GetUnlockPrice(string cardName) { }

	public bool IsLevelUpAlert(IDeckCard deckCard) { }

	public bool IsLevelUpNotification(IDeckCard deckCard) { }

	public bool IsPromoteNotification(IDeckCard deckCard) { }

	public UniTask LevelUp(IDeckCard dataDeckCard, CancellationToken token) { }

	public void RefreshLevelUpAlerts() { }

	[CompilerGenerated]
	public void remove_OnCardChanged(Action<IDeckCard> value) { }

	[CompilerGenerated]
	public void remove_OnCardsChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnShardsChanged(Action value) { }

	public void RequestFoundCardChange(CardTypes cardType = -1) { }

	public void RequestFoundCardChange(IDeckCard deckCard) { }

}

