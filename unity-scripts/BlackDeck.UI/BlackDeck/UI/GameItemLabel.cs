using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GameItemLabel : BaseElement
{
	[SerializeField]
	private TMP_Text label;

	private ILocalization _localization;

	private IModuleConfigCards _cards;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeaturePackage _featurePackage;

	private IFeatureCardSkins _featureCardSkins;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelItem item)
	{
	}

	public void Setup(ILootPackage package)
	{
	}

	public void Setup(IConfigCard card)
	{
	}

	public override void ResetElement()
	{
	}
}
