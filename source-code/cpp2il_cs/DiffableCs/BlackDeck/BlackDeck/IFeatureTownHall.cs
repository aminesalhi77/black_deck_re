namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTownHall : IFeature
{

	public event Action<FractionType> OnTownHallUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnTownHallUpgraded(Action<FractionType> value) { }

	public int GetAlertsCount() { }

	public int GetCurrentBonus(FractionType fractionType) { }

	public int GetCurrentLevel(FractionType fractionType) { }

	public int GetNextLevelBonus(FractionType fractionType) { }

	public ResourceType GetResourceTypeForUpgrade(FractionType fractionType) { }

	public IReadOnlyDictionary<ResourceType, Int32> GetUpgradePrice(FractionType fractionType, bool altPrice) { }

	public string GetUpgradePriceString(FractionType fractionType, bool altPrice) { }

	public bool IsCanBuyUpgrade(FractionType fractionType, bool altPrice) { }

	public bool IsCanShowAltPrice(FractionType fractionType) { }

	public bool IsLock() { }

	public bool IsMaxLevel(FractionType fractionType) { }

	[CompilerGenerated]
	public void remove_OnTownHallUpgraded(Action<FractionType> value) { }

	public UniTask UpgradeTownHall(FractionType fractionType, bool altPrice) { }

}

