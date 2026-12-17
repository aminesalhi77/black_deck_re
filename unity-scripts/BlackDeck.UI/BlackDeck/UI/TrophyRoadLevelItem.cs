using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TrophyRoadLevelItem : BaseElement
{
	[SerializeField]
	private Image outlineImage;

	[SerializeField]
	private Image backgroundImage;

	[SerializeField]
	private Image blinkImage;

	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private GameObject flagState;

	[SerializeField]
	private GameObject defaultState;

	private const int flagLevelIndex = 0;

	public void Setup(IConfigTrophyRoad config, int index = 0)
	{
	}

	public override void ResetElement()
	{
	}
}
