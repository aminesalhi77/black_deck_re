namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SpeedTimerInfoPopUp : InfoPopUp
{
	[SerializeField]
	private DownloadImage speedUpIcon; //Field offset: 0x1B8

	public SpeedTimerInfoPopUp() { }

	public virtual void ResetElement() { }

	public virtual void SetTimer(string label, string info, string icon, Color timerColor, TimeSpanMessage timeSpanMessage) { }

}

