namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureFuse : IFeature
{

	public event Action<String, Int32, String> OnSelectedCardChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnSelectedCardChanged(Action<String, Int32, String> value) { }

	public void AlertsShowed() { }

	public List<IDeckCard> CreateSubCardData(string mainFuseId) { }

	public UniTask Fuse(string fuseId, Action onComplete) { }

	public IReadOnlyList<IConfigFuseCard> GetAllMainFuses() { }

	public int GetCountAlertsInFuse() { }

	public int GetLostFuseLimit(string fuseId) { }

	public IReadOnlyList<IConfigCard> GetMainInfo() { }

	public IDeckCard GetSelectedCard(string fuseId, int slotIndex) { }

	public string GetSelectedCardId(string fuseID, int slotIndex) { }

	public FuseCardStatus GetStatus(string fuseId, int slotIndex) { }

	public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id) { }

	public TimeSpan GetTimer(string mainFuseId) { }

	public bool IsCanSelectCard(IDeckCard card, string fuseId, int slotIndex) { }

	public bool IsCardIdSelected(string fuseId, string cardId) { }

	public bool IsFuseReady(string fuseId) { }

	public bool IsLimitedEvent(string fuseId) { }

	public bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig) { }

	public bool IsLimitedTimeEvent(string mainFuseId) { }

	public bool IsPossibleUseCard(IDeckCard card) { }

	[CompilerGenerated]
	public void remove_OnSelectedCardChanged(Action<String, Int32, String> value) { }

	public void RemoveSelectedCard(List<String> cardIds) { }

	public void SelectCard(string fuseId, int slotIndex, string fullCardId) { }

}

