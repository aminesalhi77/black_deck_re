using UnityEngine;

namespace BlackDeck.Battle;

public class BattleCardArray
{
	public BattleCard Card { get; private set; }

	public bool LeaderSlot { get; set; }

	private RectTransform RectTransform { get; }

	public BattleCardArray(RectTransform rectTransform)
	{
	}

	public void SetCard(int slot, BattleCard card, bool isDefault = true)
	{
	}

	public void ClearCard()
	{
	}
}
