using UnityEngine;

namespace BlackDeck.UI;

public class SpeedTimerInfoPopUp : InfoPopUp
{
	[SerializeField]
	private DownloadImage speedUpIcon;

	public override void SetTimer(string label, string info, string icon, Color timerColor, TimeSpanMessage timeSpanMessage)
	{
	}

	public override void ResetElement()
	{
	}
}
