using UnityEngine;

namespace BlackDeck.Config;

internal class ConfigLiveOpsSummonRaw : ConfigLiveOpsSummon
{
	[SerializeField]
	private LiveOpsSummonProbabilityRaw[] summonProbability;

	[SerializeField]
	private LiveOpsSummonCardsRaw[] summonCards;

	[SerializeField]
	private string summonCurrency;

	public override void OnAfterDeserialize()
	{
	}

	private DataSummonPanelConfig CreteSummonPanels(LiveOpsSummonProbabilityRaw[] probabilitys, LiveOpsSummonCardsRaw[] cards)
	{
		return null;
	}

	private DataSummonItem CreteSummonPanel(LiveOpsSummonProbabilityRaw probability, LiveOpsSummonCardsRaw card)
	{
		return null;
	}
}
