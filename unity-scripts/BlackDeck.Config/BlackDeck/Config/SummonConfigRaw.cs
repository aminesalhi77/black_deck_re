using UnityEngine;

namespace BlackDeck.Config;

internal class SummonConfigRaw : SummonConfig, ISerializationCallbackReceiver
{
	private const string HERO = "Hero";

	private const string REGULAR = "Regular";

	private const string ELITE = "Elite";

	private const string PREMIUM = "Premium";

	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityRegular;

	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityElite;

	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityHero;

	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityPremium;

	[SerializeField]
	private SummonCardsRaw[] summonCardsRegular;

	[SerializeField]
	private SummonCardsRaw[] summonCardsElite;

	[SerializeField]
	private SummonCardsRaw[] summonCardsHero;

	[SerializeField]
	private SummonCardsRaw[] summonCardsPremium;

	[SerializeField]
	private SummonPriceRaw summonPrice;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	private DataSummonPanelConfig CreteSummonPanels(string name, SummonProbabilityRaw[] probabilitys, SummonCardsRaw[] cards, string price)
	{
		return null;
	}

	private DataSummonItem CreteSummonPanel(SummonProbabilityRaw probability, SummonCardsRaw card, ConfigEnums.SummonRarityType summonRarityType)
	{
		return null;
	}

	private ConfigEnums.SummonRarityType GetSummonRarityType(string name, ConfigEnums.RarityType rarityType)
	{
		return ConfigEnums.SummonRarityType.UnitCommon;
	}
}
