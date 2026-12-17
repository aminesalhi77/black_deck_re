namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class Alert : BaseElement
{
	[NullableContext(0)]
	private enum ColorState
	{
		Red = 0,
		Green = 1,
	}

	[SerializeField]
	private GameObject rootChild; //Field offset: 0x30
	[SerializeField]
	private TMP_Text counterText; //Field offset: 0x38
	[SerializeField]
	[Space]
	private GameObject redState; //Field offset: 0x40
	[SerializeField]
	private GameObject greenState; //Field offset: 0x48

	public Alert() { }

	private void SetColorState(ColorState state) { }

	public void UpdateAlert(int counter) { }

}

