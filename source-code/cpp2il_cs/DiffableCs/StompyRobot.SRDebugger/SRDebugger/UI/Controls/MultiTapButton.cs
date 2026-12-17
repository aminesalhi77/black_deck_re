namespace SRDebugger.UI.Controls;

public class MultiTapButton : Button
{
	private float _lastTap; //Field offset: 0x108
	private int _tapCount; //Field offset: 0x10C
	public int RequiredTapCount; //Field offset: 0x110
	public float ResetTime; //Field offset: 0x114

	public MultiTapButton() { }

	[NullableContext(1)]
	public virtual void OnPointerClick(PointerEventData eventData) { }

}

