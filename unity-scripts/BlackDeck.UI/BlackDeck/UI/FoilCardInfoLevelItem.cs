using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class FoilCardInfoLevelItem : PoolElement
{
	[SerializeField]
	private GameObject levelOpenPanel;

	[SerializeField]
	private GameObject levelClosePanel;

	[SerializeField]
	[Space]
	private TMP_Text foilOpenLevelText;

	[SerializeField]
	private TMP_Text foilCloseLevelText;

	[SerializeField]
	[Space]
	private TMP_Text firstStatText;

	[SerializeField]
	private TMP_Text secondStatText;

	[SerializeField]
	private TMP_Text thirdStatText;

	[SerializeField]
	[Space]
	private GameObject highlightPanel;

	[Space]
	[SerializeField]
	private Image lockStateImage;

	[SerializeField]
	[Space]
	private Image topLineImage;

	private readonly string _levelFormat;

	private readonly string _statFormat;

	private readonly string _statLocKey;

	public void Setup(FoilCardInfoPopUpDynamicController controller)
	{
	}

	public override void ResetElement()
	{
	}
}
