namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/RescalePanels/ResizePanel")]
public class ResizePanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
	public Vector2 minSize; //Field offset: 0x20
	public Vector2 maxSize; //Field offset: 0x28
	[Nullable(1)]
	private RectTransform rectTransform; //Field offset: 0x30
	private Vector2 currentPointerPosition; //Field offset: 0x38
	private Vector2 previousPointerPosition; //Field offset: 0x40
	private float ratio; //Field offset: 0x48

	public ResizePanel() { }

	private void Awake() { }

	[NullableContext(1)]
	public override void OnDrag(PointerEventData data) { }

	[NullableContext(1)]
	public override void OnPointerDown(PointerEventData data) { }

}

