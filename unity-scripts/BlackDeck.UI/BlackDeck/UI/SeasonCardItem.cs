using UnityEngine;

namespace BlackDeck.UI;

public class SeasonCardItem : CardBaseUI
{
	[SerializeField]
	[Header("SeasonCardItem")]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private SeasonWeekAvailabilityUI seasonWeekAvailabilityUi;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigCard config, int? availableWeek, bool isAvailable)
	{
	}

	public override void ResetElement()
	{
	}

	protected override bool RarityFrameVisible()
	{
		return false;
	}
}
