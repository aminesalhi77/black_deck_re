using UnityEngine;

namespace BlackDeck.UI;

public class SummonTypeLiveOpsTab : SummonTypeTab
{
	[SerializeField]
	private DownloadImage chipIcon;

	[SerializeField]
	private GameObject chipCountState;

	[SerializeField]
	private GameObject chipState;

	public override void Setup(string summonType, string localizationKey, string iconName, int amount)
	{
	}

	public override void ResetElement()
	{
	}
}
