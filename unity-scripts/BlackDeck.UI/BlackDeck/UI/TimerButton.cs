using UnityEngine;

namespace BlackDeck.UI;

public class TimerButton : BaseElement
{
	[SerializeField]
	private GameObject enableState;

	[SerializeField]
	private GameObject disableState;

	[SerializeField]
	private TimerBarUI timer;

	public bool IsEnable => false;

	public void SetActive(bool isActive)
	{
	}

	public void SetTimerText(string timeText)
	{
	}
}
