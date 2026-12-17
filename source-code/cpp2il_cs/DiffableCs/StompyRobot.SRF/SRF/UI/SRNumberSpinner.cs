namespace SRF.UI;

[AddComponentMenu("SRF/UI/SRNumberSpinner")]
[Nullable(0)]
[NullableContext(1)]
public class SRNumberSpinner : InputField
{
	private double _currentValue; //Field offset: 0x220
	private double _dragStartAmount; //Field offset: 0x228
	private double _dragStep; //Field offset: 0x230
	public float DragSensitivity; //Field offset: 0x238
	public double MaxValue; //Field offset: 0x240
	public double MinValue; //Field offset: 0x248

	public SRNumberSpinner() { }

	protected virtual void Awake() { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	public virtual void OnDrag(PointerEventData eventData) { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnPointerUp(PointerEventData eventData) { }

}

