using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class SkillUpgradePanel : PoolElement
{
	private readonly List<PoolElement> _dynamicElements;

	[SerializeField]
	private SkillUpgradeSlot skillUpgradeSlot;

	[SerializeField]
	private RectTransform skillContainer;

	public void Setup(IDeckCard deckCard, ConfigEnums.AbilitySlot slot, int oldLevel, int newLevel)
	{
	}

	public override void ResetElement()
	{
	}
}
