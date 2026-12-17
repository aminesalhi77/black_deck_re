namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardLevelUp : IFeature
{

	public event Action<IDataEventCardLevelUp> OnCardLevelUp
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardLevelUp(Action<IDataEventCardLevelUp> value) { }

	public UniTask CardLevelUp(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards) { }

	public bool CheckLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards) { }

	public List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard) { }

	public ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card) { }

	public ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp) { }

	public int GetCardTotalExp(IDeckCard card) { }

	public int GetExpForLevel(int level, IDeckCard card) { }

	public int GetExpForLevel(int level, int rank) { }

	public int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard) { }

	public int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards) { }

	[CompilerGenerated]
	public void remove_OnCardLevelUp(Action<IDataEventCardLevelUp> value) { }

}

