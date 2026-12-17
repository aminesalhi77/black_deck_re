using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinNamePanel : BaseElement
{
	[SerializeField]
	private TMP_Text nameText;

	private IFeatureCardSkins _featureCardSkins;

	private const string NameFormat = "<color=#{0}><sprite name=\"HangerIcon\" color=#{0}> {1}";

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup(IConfigCardSkin cardSkin)
	{
	}

	public void SetupEmpty()
	{
	}
}
