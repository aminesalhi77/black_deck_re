namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCodex : IFeature
{

	public event Action OnCodexChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCodexChanged(Action value) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> ClaimReward(string cardId, CancellationToken token) { }

	public IEnumerable<IConfigCard> GetAllCards() { }

	public IReadOnlyList<IDataModelItem> GetCardReward(string cardId) { }

	public IEnumerable<IConfigCard> GetCardsByFraction(FractionType fraction) { }

	public int GetFoundCardsCount(FractionType fraction = 0) { }

	public int GetNewCardsCount(FractionType fraction = 0) { }

	public int GetNotClaimRewardCardsCount(FractionType fraction = 0) { }

	public IEnumerable<IDataModelMission> GetProgressMissionsToCollect() { }

	public int GetTotalCardsCount(FractionType fraction = 0) { }

	public bool IsCardFound(string cardId) { }

	public bool IsCardNew(string cardId) { }

	public bool IsCardReward(string cardId) { }

	public UniTask MarkAsSeen(string cardId, Action action, CancellationToken token) { }

	[NullableContext(0)]
	public UniTask<Boolean> RefreshFoundCards(CancellationToken token) { }

	[CompilerGenerated]
	public void remove_OnCodexChanged(Action value) { }

}

