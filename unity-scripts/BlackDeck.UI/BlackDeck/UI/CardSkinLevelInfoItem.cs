using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public sealed class CardSkinLevelInfoItem : PoolElement
{
	[SerializeField]
	[Space]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text firstStatText;

	[SerializeField]
	private TMP_Text secondStatText;

	[Space]
	[SerializeField]
	private GameObject highlightPanel;

	[Space]
	[SerializeField]
	private Image lockStateImage;

	[SerializeField]
	private Image topLineImage;

	private const string GreenColorHex = "#5FFF00";

	private const string GrayColorHex = "#9D9D9D";

	private const string LevelFormat = "<color={0}>+{1}";

	private const string StatFormat = "{0} +{1}";

	private ILocalization _localization;

	private IFeatureCardSkins _featureCardSkins;

	public override void OnCreate()
	{
	}

	public void Setup(CardSkinLevelInfoDynamicController controller)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetupStatText(TMP_Text statText, ConfigEnums.AbilityStatsType statType, float statValue)
	{
	}
}
