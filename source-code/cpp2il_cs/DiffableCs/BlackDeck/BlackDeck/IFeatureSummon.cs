namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureSummon : IFeature
{

	public event Action<IDataEventSummon> OnSummon
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool CanPurchaseChipsViaGems
	{
		 get { } //Length: 0
	}

	public bool Is3DChip
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnSummon(Action<IDataEventSummon> value) { }

	public bool CheckSummonChipPrice(string summonType, int amount) { }

	public bool CheckSummonPrice(string summonType, bool isPriceGem, int amount) { }

	public bool CheckSummonPrice10(string summonType) { }

	public bool get_CanPurchaseChipsViaGems() { }

	public bool get_Is3DChip() { }

	public int GetChipPrice(string summonType) { }

	public Dictionary<SummonRarityType, Single> GetMultipliedSummonDropRates(string summonType) { }

	public IReadOnlyList<IDataSummonCard> GetPossibleCards(string summonType) { }

	public string GetRarityName(SummonRarityType rarity) { }

	public string GetRarityStringColor(RarityType rarity) { }

	public RarityType GetRarityType(SummonRarityType summonRarityType) { }

	public IReadOnlyDictionary<SummonRarityType, Single> GetRawSummonDropRates(string summonType) { }

	public string GetSummonChipCurrency(string summonType) { }

	public Dictionary<SummonRarityType, Single> GetSummonDropRates(string summonType) { }

	public IDataSummonItem GetSummonItem(string summonType, SummonRarityType rarity) { }

	public IDataSummonPanelConfig GetSummonPanelConfig(string summonType) { }

	public int GetSummonPrice(string summonType) { }

	public int GetSummonPrice10(string summonType) { }

	public int GetSummonPriceCustom(string summonType, int gemCount) { }

	public IBaseWindow OpenSummonWindow(int tabIndex = 0, string tab = "") { }

	[CompilerGenerated]
	public void remove_OnSummon(Action<IDataEventSummon> value) { }

	public void Summon(string summonType, int amount, bool isChips = false, bool isRewardAd = false) { }

}

