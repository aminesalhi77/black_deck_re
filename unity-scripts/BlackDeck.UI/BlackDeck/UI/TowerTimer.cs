using UnityEngine;

namespace BlackDeck.UI;

public class TowerTimer : TimerUI
{
	[SerializeField]
	[Space]
	private GameObject label;

	[SerializeField]
	private GameObject timerLabel;

	protected override void OnComplete()
	{
	}

	public override void Show()
	{
	}

	public override void Hide()
	{
	}
}
