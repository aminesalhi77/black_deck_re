using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MoneyBoxProgressBar : MonoBehaviour
{
	[SerializeField]
	private TMP_Text startValueLabel;

	[SerializeField]
	private TMP_Text endValueLabel;

	[SerializeField]
	private TMP_Text currentValueLabel;

	[SerializeField]
	private Slider progressBar;

	[SerializeField]
	private RectTransform bubble;

	[SerializeField]
	private RectTransform bubblePosition;

	private MoneyBoxProgressData _data;

	private int _currentValue;

	public void SetData(MoneyBoxProgressData data)
	{
	}

	public int GetCurrentValue()
	{
		return 0;
	}

	public void SetCurrentValue(int value)
	{
	}

	private void SetFull()
	{
	}
}
