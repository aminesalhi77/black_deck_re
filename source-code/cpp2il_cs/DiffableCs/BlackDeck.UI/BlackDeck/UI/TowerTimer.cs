namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerTimer : TimerUI
{
	[SerializeField]
	[Space]
	private GameObject label; //Field offset: 0x48
	[SerializeField]
	private GameObject timerLabel; //Field offset: 0x50

	public TowerTimer() { }

	public virtual void Hide() { }

	protected virtual void OnComplete() { }

	public virtual void Show() { }

}

