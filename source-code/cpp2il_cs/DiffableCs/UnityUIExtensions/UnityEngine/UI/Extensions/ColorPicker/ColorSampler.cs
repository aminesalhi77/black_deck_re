namespace UnityEngine.UI.Extensions.ColorPicker;

[Nullable(0)]
[NullableContext(1)]
public class ColorSampler : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
{
	private Vector2 m_screenPos; //Field offset: 0x20
	[SerializeField]
	protected Button sampler; //Field offset: 0x28
	private RectTransform sampleRectTransform; //Field offset: 0x30
	[SerializeField]
	protected Outline samplerOutline; //Field offset: 0x38
	protected Texture2D screenCapture; //Field offset: 0x40
	public ColorChangedEvent oncolorSelected; //Field offset: 0x48
	protected Color color; //Field offset: 0x50

	public ColorSampler() { }

	protected override void HandleSamplerColoring() { }

	protected override void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	protected override void SelectColor() { }

	protected override void Update() { }

}

