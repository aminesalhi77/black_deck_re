using System;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BigAlertPanel : BaseElement
{
	[SerializeField]
	private GameObject alertIconState;

	[SerializeField]
	private GameObject townHallAlertIconState;

	[SerializeField]
	private TMP_Text alertText;

	[SerializeField]
	private GameObject buttonState;

	private Action? _onGoTap;

	public override void ResetElement()
	{
	}

	public void SetupEvolveAlertState(bool isMaxLevel, bool isMaxRank, int maxLevel)
	{
	}

	public void SetupUpgradeSkillsState()
	{
	}

	public void SetupMaxLevelReachedState(bool isMaxRank)
	{
	}

	public void SetupMaxLevelReachedEpicLegendState()
	{
	}

	public void OnGoTap()
	{
	}
}
