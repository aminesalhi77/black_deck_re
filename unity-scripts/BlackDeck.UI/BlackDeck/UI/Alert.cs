using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class Alert : BaseElement
{
	private enum ColorState
	{
		Red = 0,
		Green = 1
	}

	[SerializeField]
	private GameObject rootChild;

	[SerializeField]
	private TMP_Text counterText;

	[Space]
	[SerializeField]
	private GameObject redState;

	[SerializeField]
	private GameObject greenState;

	public void UpdateAlert(int counter)
	{
	}

	private void SetColorState(ColorState state)
	{
	}
}
