using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardUpgradeConfig", menuName = "ScriptableObject/Configs/CardUpgradeConfig", order = 0)]
internal class CardUpgradeConfig : BaseConfig, IConfigCardUpgrade, IAutoConfigurable, ISerializationCallbackReceiver
{
	[SerializeField]
	[Header("Upgrade Config")]
	[Header("Data")]
	private List<LevelExpList> cardLevelExp;

	[Space]
	[SerializeField]
	private List<int> levelUpSacrificePrices;

	[SerializeField]
	private List<int> levelUpSacrificeExp;

	[SerializeField]
	private List<float> levelUpSacrificeExpMultByLevel;

	[SerializeField]
	[Space]
	private List<int> evolveSacrificePrices;

	[Space]
	[SerializeField]
	private List<int> abilityUpgradeSacrificePrices;

	[Space]
	[SerializeField]
	private List<AscensionPrice> ascensionPrices;

	[SerializeField]
	private List<SoulCraftPrice> soulCraftPrices;

	[SerializeField]
	private List<EvolveClassPointsBonus> evolveClassPointsBonuses;

	private List<ObscuredInt> _obscuredLevelUpSacrificePrices;

	private List<ObscuredInt> _obscuredEvolveSacrificePrices;

	private List<ObscuredInt> _obscuredAbilityUpgradeSacrificePrices;

	private Dictionary<ConfigEnums.RarityType, EvolveClassPointsBonus> _evolveClassPointsBonuses;

	private const int brewIndex = 17;

	private List<int>? _cardMaxLevel;

	public IReadOnlyList<int> CardMaxLevel => null;

	public IReadOnlyList<ILevelExpList> CardLevelExp => null;

	public IReadOnlyList<int> LevelUpSacrificeExp => null;

	public IReadOnlyList<float> LevelUpSacrificeExpMultByLevel => null;

	public IReadOnlyList<IAscensionPrice> AscensionPrices => null;

	public IReadOnlyList<ISoulCraftPrice> SoulCraftPrices => null;

	public int GetBrewIndex => 0;

	public IReadOnlyList<ObscuredInt> LevelUpSacrificePrices => null;

	public IReadOnlyList<ObscuredInt> EvolveSacrificePrices => null;

	public IReadOnlyList<ObscuredInt> AbilityUpgradeSacrificePrices => null;

	public int CardBaseMaxLevel(IConfigTownHallCardLevelsCap capConfig)
	{
		return 0;
	}

	public int GetCardMaxLevel(int rank, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig)
	{
		return 0;
	}

	public int GetCardLevelExp(int level, int rank)
	{
		return 0;
	}

	public void GetCardLevelByExp(int exp, int rank, int maxLevel, out int level, out int excessExp)
	{
		level = default;
		excessExp = default;
	}

	public void GetCardLevelByExpClampToMaxLevel(int exp, int rank, int maxLevel, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig, out int level, out int excessExp)
	{
		level = default;
		excessExp = default;
	}

	public int GetEvolveClassPointsBonus(ConfigEnums.RarityType rarityType, int rank)
	{
		return 0;
	}

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnAfterDeserialize()
	{
	}

	protected void SetAscensionPricesRawData(List<List<int>> data)
	{
	}

	public void UpdateConfig(bool strict)
	{
	}
}
