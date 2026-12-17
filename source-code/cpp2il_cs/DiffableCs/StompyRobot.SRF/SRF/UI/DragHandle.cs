namespace SRF.UI;

[Nullable(0)]
[NullableContext(1)]
public class DragHandle : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private CanvasScaler _canvasScaler; //Field offset: 0x20
	private float _delta; //Field offset: 0x28
	private float _startValue; //Field offset: 0x2C
	public Axis Axis; //Field offset: 0x30
	public bool Invert; //Field offset: 0x34
	public float MaxSize; //Field offset: 0x38
	public LayoutElement TargetLayoutElement; //Field offset: 0x40
	public RectTransform TargetRectTransform; //Field offset: 0x48

	private float Mult
	{
		private get { } //Length: 24
	}

	public DragHandle() { }

	private void CommitCurrentValue() { }

	private float get_Mult() { }

	private float GetCurrentValue() { }

	private float GetMaxSize() { }

	private float GetMinSize() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnEndDrag(PointerEventData eventData) { }

	private void SetCurrentValue(float value) { }

	private void Start() { }

	private bool Verify() { }

}

