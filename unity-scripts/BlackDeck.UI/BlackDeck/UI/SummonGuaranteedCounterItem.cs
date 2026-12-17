using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SummonGuaranteedCounterItem : PoolElement
{
	[SerializeField]
	private Slider counterSlider;

	[SerializeField]
	[Space]
	private Image cardsImage;

	[Space]
	[SerializeField]
	private TMP_Text cardRarityText;

	[SerializeField]
	private TMP_Text rarityCounterText;

	[SerializeField]
	[Space]
	private GameObject glowEffect;

	[SerializeField]
	private TMP_Text eventMultiplierText;

	private string _summonType;

	private int _maxCounter;

	private int _index;

	public override void ResetElement()
	{
	}

	public void Setup(string summonType, string colorString, string rarityText, int currentCounter, int maxCounter, int index, float eventMultiplier)
	{
	}

	public void ShowInfoOnClick()
	{
	}
}
