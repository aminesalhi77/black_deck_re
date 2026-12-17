using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarBastionHeaderPanel : BaseElement
{
	[SerializeField]
	private Image slotTypeImage;

	[SerializeField]
	private Sprite godSlotSprite;

	[SerializeField]
	private Sprite unitSlotSprite;

	[Space]
	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	[Space]
	private GameObject scorePanelObject;

	[SerializeField]
	private RectTransform scorePanelRect;

	[SerializeField]
	private TMP_Text scoreText;

	private readonly string BastionInfoLocKey;

	public void Setup(bool isGodsSlot, string infoTextString, bool isShowScorePanel, int bastionScore = 0)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnScorePanelTap()
	{
	}

	private void ShowTotalScoreInfoPopUp(RectTransform rect)
	{
	}
}
