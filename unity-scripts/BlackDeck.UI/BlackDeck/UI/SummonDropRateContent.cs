using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SummonDropRateContent : PoolElement
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private GridLayoutGroup gridLayoutGroup;

	[SerializeField]
	private float verticalPadding;

	private readonly List<IConfigCard> _cards;

	private bool _isVisible;

	public override void ResetElement()
	{
	}

	public void AddCard(IConfigCard card)
	{
	}

	public void UpdateSize()
	{
	}

	public void SetVisible(bool isVisible)
	{
	}
}
