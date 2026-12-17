using BlackDeck;
using BlackDeck.UI;
using UnityEngine;
using UnityEngine.UI;

public class TrophyRoadColorElement : BaseElement
{
	[SerializeField]
	private Image mainColorImage;

	[SerializeField]
	private Image extraColor1Image;

	[SerializeField]
	private Image extraColor2Image;

	public void Setup(IConfigTrophyRoad configTrophyRoad)
	{
	}

	public override void ResetElement()
	{
	}

	private void SetImageColor(Image image, Color color)
	{
	}
}
