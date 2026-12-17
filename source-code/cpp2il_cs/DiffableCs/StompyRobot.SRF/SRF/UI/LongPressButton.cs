namespace SRF.UI;

[AddComponentMenu("SRF/UI/Long Press Button")]
[Nullable(0)]
[NullableContext(1)]
public class LongPressButton : Button
{
	private bool _handled; //Field offset: 0x108
	[SerializeField]
	private ButtonClickedEvent _onLongPress; //Field offset: 0x110
	private bool _pressed; //Field offset: 0x118
	private float _pressedTime; //Field offset: 0x11C
	public float LongPressDuration; //Field offset: 0x120

	public ButtonClickedEvent onLongPress
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public LongPressButton() { }

	public ButtonClickedEvent get_onLongPress() { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnPointerExit(PointerEventData eventData) { }

	public virtual void OnPointerUp(PointerEventData eventData) { }

	public void set_onLongPress(ButtonClickedEvent value) { }

	private void Update() { }

}

