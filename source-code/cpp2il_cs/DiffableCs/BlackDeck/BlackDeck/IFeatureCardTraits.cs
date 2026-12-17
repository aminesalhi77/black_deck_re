namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardTraits : IFeature
{

	public event Action<IDataEventCardTraitify> OnCardTraitify
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardTraitify(Action<IDataEventCardTraitify> value) { }

	public bool CheckTraitLevelUp(IDeckCard card, int sacrificeCount) { }

	public List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard) { }

	public int GetSacrificeCardRankForTraitify(IDeckCard card) { }

	public int GetSacrificeCountForTraitify(IDeckCard card) { }

	public bool IsCanTraits(IDeckCard card) { }

	public bool IsEnoughResourcesToTrait(IDeckCard card) { }

	public bool IsSupportTraits(IConfigCard card) { }

	public int PriceCoinTraitLevelUp(IDeckCard card) { }

	public int PriceStarDustTraitLevelUp(IDeckCard card) { }

	[CompilerGenerated]
	public void remove_OnCardTraitify(Action<IDataEventCardTraitify> value) { }

	public UniTask TraitLevelUp(IDeckCard upgradeCard, IReadOnlyList<ICardBase> sacrifices, CancellationToken token) { }

}

