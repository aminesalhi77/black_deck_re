using System;
using BlackDeck;
using BlackDeck.UI;
using UnityEngine;

public class SeasonSmallPromoCardItem : MonoBehaviour
{
	[SerializeField]
	private CardFakeUI cardFakeUI;

	private IConfigCard? _configCard;

	private Action<IConfigCard>? _onClick;

	public void Setup(IConfigCard cardConfig, Action<IConfigCard>? onClick)
	{
	}

	public void OnInfoButtonClick()
	{
	}
}
