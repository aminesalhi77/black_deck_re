using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SkillPanel : PoolElement
{
	[SerializeField]
	private DownloadImage iconImage;

	[SerializeField]
	private TMP_Text labelText;

	[SerializeField]
	private TMP_Text infoText;

	private IFeatureCardInfo _featureCardInfo;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, IConfigAbilityBase skillData, ConfigEnums.AbilitySlot slotType, int level)
	{
	}

	public override void ResetElement()
	{
	}
}
