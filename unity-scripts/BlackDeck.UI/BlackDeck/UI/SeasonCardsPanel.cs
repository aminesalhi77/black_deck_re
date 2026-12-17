using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class SeasonCardsPanel : BaseElement
{
	[SerializeField]
	private List<SeasonCardItem> items;

	private Action _onClick;

	public void Setup(IReadOnlyList<IConfigCard> cards, int currentWeek, ISeasonCardSchedule cardSchedule, Action onClick)
	{
	}

	public override void ResetElement()
	{
	}

	private List<int> GetCenteredIndexes(int cardsCount)
	{
		return null;
	}

	public void OnClick()
	{
	}
}
