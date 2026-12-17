namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SliderPanel : BaseElement
{
	[NullableContext(0)]
	internal class SliderPanelEvent : UnityEvent<Int32>
	{

		public SliderPanelEvent() { }

	}

	[SerializeField]
	private Slider slider; //Field offset: 0x30
	[SerializeField]
	private TMP_Text label; //Field offset: 0x38
	[SerializeField]
	private SwapStateButton incrementButton; //Field offset: 0x40
	[SerializeField]
	private SwapStateButton decrementButton; //Field offset: 0x48
	[SerializeField]
	private SwapStateButton maxButton; //Field offset: 0x50
	[SerializeField]
	private SliderPanelEvent onValueChanged; //Field offset: 0x58

	public SliderPanelEvent OnValueChanged
	{
		 get { } //Length: 8
	}

	public int Value
	{
		 get { } //Length: 136
	}

	public SliderPanel() { }

	public void Decrement() { }

	public SliderPanelEvent get_OnValueChanged() { }

	public int get_Value() { }

	public void Increment() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValueChangedHandler(float value) { }

	private void Redraw() { }

	public void SetMax() { }

	public void Setup(int min, int max, int value) { }

}

