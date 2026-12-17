using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TownHallStatPanel : BaseElement
{
	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text valueText;

	public void Setup(int level)
	{
	}

	public override void ResetElement()
	{
	}
}
