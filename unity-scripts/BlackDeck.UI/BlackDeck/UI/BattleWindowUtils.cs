using System;
using UnityEngine;

namespace BlackDeck.UI;

public class BattleWindowUtils : IBattleWindowUtils
{
	public BattleWindowFields Fields { private get; set; }

	public void ResetElement()
	{
	}

	public void OpenLeaveWindow(ConfigEnums.GameMode gameMode, Action onClick)
	{
	}

	public void OpenAutoplayInfo(Vector3 position)
	{
	}

	public void SetPowersInfoDebug(bool isPowersInfoDebug)
	{
	}

	public void SetMoveInfoDebug(bool isMoveInfoDebug)
	{
	}

	public void ShowBalanceInfoDebug()
	{
	}

	public void HideBalanceInfoDebug()
	{
	}

	public void ShowTurnBasedDebug()
	{
	}

	public void HideTurnBasedDebug()
	{
	}

	public void ClearDebug()
	{
	}
}
