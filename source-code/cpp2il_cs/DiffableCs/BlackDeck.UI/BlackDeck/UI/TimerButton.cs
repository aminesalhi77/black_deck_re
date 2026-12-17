namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TimerButton : BaseElement
{
	[SerializeField]
	private GameObject enableState; //Field offset: 0x30
	[SerializeField]
	private GameObject disableState; //Field offset: 0x38
	[SerializeField]
	private TimerBarUI timer; //Field offset: 0x40

	public bool IsEnable
	{
		 get { } //Length: 28
	}

	public TimerButton() { }

	public bool get_IsEnable() { }

	public void SetActive(bool isActive) { }

	public void SetTimerText(string timeText) { }

}

