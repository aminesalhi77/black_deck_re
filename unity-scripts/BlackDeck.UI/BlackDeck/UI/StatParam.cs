using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class StatParam : MonoBehaviour
{
	[SerializeField]
	private RectTransform nameRectTransform;

	[SerializeField]
	private TMP_Text valueText;

	[SerializeField]
	private string goodValueFormat;

	[SerializeField]
	private string badValueFormat;

	public void Setup(string oldValue, string newValue, bool isGood)
	{
	}
}
