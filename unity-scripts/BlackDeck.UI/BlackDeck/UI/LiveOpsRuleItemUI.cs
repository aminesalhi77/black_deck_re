using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LiveOpsRuleItemUI : PoolElement
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private DownloadImage iconDownloadImage;

	[SerializeField]
	private TMP_Text eventPointsText;

	[Space]
	[SerializeField]
	private Image backImage;

	[SerializeField]
	private Image titleBackImage;

	[Space]
	[SerializeField]
	private LayoutElement layoutElement;

	[SerializeField]
	private LayoutElement iconLayoutElement;

	public void SetTitleText(string titleText)
	{
	}

	public void SetPointsText(string pointsText)
	{
	}

	public void SetIconSprite(string iconSprite)
	{
	}

	public void DisableIconSprite()
	{
	}

	public void SetBacksColor(Color backColor, Color titleBackColor)
	{
	}

	public void SetLayoutParams(float width, float height)
	{
	}

	public void SetIconLayoutPreferredWidth(float preferredWidth)
	{
	}

	public override void ResetElement()
	{
	}
}
