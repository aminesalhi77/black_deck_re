using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class CardUIUpgradeAfterBattleContainer : BaseElement
{
	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private Transform cardsRoot;

	private readonly List<CardUIUpgradeAfterBattle> _items;

	public Transform CardsRoot => null;

	public void Setup(Dictionary<string, ICardLevelProgress> upgradeValues, bool isShowDamage)
	{
	}

	public override void ResetElement()
	{
	}

	public void PlayUpgradeCardsAnimations()
	{
	}
}
