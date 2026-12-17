using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class ButtonsBar : BaseElement
{
	[SerializeField]
	private List<ButtonBar> buttons;

	[SerializeField]
	private GameObject decorLeft;

	[SerializeField]
	private GameObject decorRight;

	[SerializeField]
	private int maxPageDecor;

	public void Setup(bool isGods, int isGodsIndex, int count)
	{
	}

	public void SetState(int index)
	{
	}
}
