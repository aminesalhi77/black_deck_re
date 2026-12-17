namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardEvolve : IFeature
{

	public event Action<IDataEventCardEvolve> OnCardEvolve
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnCardEvolve(Action<IDataEventCardEvolve> value) { }

	public UniTask CardEvolve(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards) { }

	public bool CheckEvolvePrice(IDeckCard card) { }

	public List<ICardBase> GetAllSacrificeCards(IDeckCard card) { }

	public int GetEvolvePrice(IDeckCard card) { }

	public int GetSacrificeCountForEvolve(IDeckCard card) { }

	public bool IsCardReadyToEvolve(IDeckCard card) { }

	[CompilerGenerated]
	public void remove_OnCardEvolve(Action<IDataEventCardEvolve> value) { }

}

