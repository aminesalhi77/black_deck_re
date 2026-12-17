namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TimerBarUI : BaseElement
{
	[SerializeField]
	[Space]
	private RectTransform backgroundRect; //Field offset: 0x30
	[SerializeField]
	private RectTransform textRect; //Field offset: 0x38
	[SerializeField]
	private RectTransform clockRect; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TMP_Text timerText; //Field offset: 0x48
	[SerializeField]
	private Image backgroundImage; //Field offset: 0x50
	[SerializeField]
	[Space]
	private List<Sprite> backgroundSprites; //Field offset: 0x58
	[SerializeField]
	[Space]
	private bool useUpdateSize; //Field offset: 0x60

	public TimerBarUI() { }

	public void SetBackground(TimerStyleType styleType) { }

	public void SetBackgroundAlpha(float alpha) { }

	public void SetColor(Color color) { }

	public void SetText(string text) { }

	private void UpdateSize() { }

}

