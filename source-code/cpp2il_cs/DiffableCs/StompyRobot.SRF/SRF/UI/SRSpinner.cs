namespace SRF.UI;

[AddComponentMenu("SRF/UI/Spinner")]
[Nullable(0)]
[NullableContext(1)]
public class SRSpinner : Selectable, IDragHandler, IEventSystemHandler, IBeginDragHandler
{
	[NullableContext(0)]
	internal class SpinEvent : UnityEvent
	{

		public SpinEvent() { }

	}

	private float _dragDelta; //Field offset: 0x100
	[SerializeField]
	private SpinEvent _onSpinDecrement; //Field offset: 0x108
	[SerializeField]
	private SpinEvent _onSpinIncrement; //Field offset: 0x110
	public float DragThreshold; //Field offset: 0x118

	public SpinEvent OnSpinDecrement
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public SpinEvent OnSpinIncrement
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public SRSpinner() { }

	public SpinEvent get_OnSpinDecrement() { }

	public SpinEvent get_OnSpinIncrement() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	private void OnDecrement(int amount) { }

	public override void OnDrag(PointerEventData eventData) { }

	private void OnIncrement(int amount) { }

	public void set_OnSpinDecrement(SpinEvent value) { }

	public void set_OnSpinIncrement(SpinEvent value) { }

}

