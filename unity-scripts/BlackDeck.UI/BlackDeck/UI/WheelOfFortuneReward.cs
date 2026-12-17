using Coffee.UIEffects;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class WheelOfFortuneReward : BaseElement
{
	[SerializeField]
	private UIShadow shadow;

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private Vector2 effectDistance;

	public void Setup(string spriteName, string text)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateShadow()
	{
	}
}
