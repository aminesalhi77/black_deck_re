using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

[PoolIgnore]
public class CardHeroUI : CardUI
{
	[SerializeField]
	private CanvasGroup normalState;

	[SerializeField]
	private CanvasGroup noSkillState;

	[SerializeField]
	private TMP_Text skillDescriptionText;

	private IFeatureCardInfo _featureCardInfo;

	public override void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false)
	{
	}
}
