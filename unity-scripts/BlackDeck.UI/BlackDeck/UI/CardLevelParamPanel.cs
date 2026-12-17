using UnityEngine;

namespace BlackDeck.UI;

public class CardLevelParamPanel : BaseElement
{
	[SerializeField]
	private UpgradeParamEffect paramEffect;

	[SerializeField]
	private UpgradeParamPanel paramPanel;

	public override void ResetElement()
	{
	}

	public void SetupParamPanel(string currentStat, string nextStat)
	{
	}

	public void PlayAnimation()
	{
	}
}
