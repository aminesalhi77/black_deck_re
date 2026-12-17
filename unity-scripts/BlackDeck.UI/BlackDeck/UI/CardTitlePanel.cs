using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardTitlePanel : BaseElement
{
	[SerializeField]
	private GameObject nameState;

	[SerializeField]
	private GameObject nameFoilState;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text nameFoilText;

	[SerializeField]
	private AttackTypeIcon attackTypeIcon;

	[SerializeField]
	private AttackTypeInfoElement attackTypeInfoElement;

	[SerializeField]
	private AttackTypeIcon attackTypeFoilIcon;

	[SerializeField]
	private AttackTypeInfoElement attackTypeFoilInfoElement;

	[SerializeField]
	private FractionIcon fractionIcon;

	private IDeckCard _cardData;

	private IFeatureCardCollection _featureCardCollection;

	public void Setup(IFeatureCardCollection featureCardCollection, IDeckCard cardData)
	{
	}

	public void UpdateInfo()
	{
	}

	public override void ResetElement()
	{
	}
}
