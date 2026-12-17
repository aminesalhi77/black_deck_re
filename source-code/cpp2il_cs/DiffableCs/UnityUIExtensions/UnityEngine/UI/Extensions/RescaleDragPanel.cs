namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/RescalePanels/RescaleDragPanel")]
[Nullable(0)]
[NullableContext(1)]
public class RescaleDragPanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
	private Vector2 pointerOffset; //Field offset: 0x20
	private RectTransform canvasRectTransform; //Field offset: 0x28
	private RectTransform panelRectTransform; //Field offset: 0x30
	private Transform goTransform; //Field offset: 0x38

	public RescaleDragPanel() { }

	private void Awake() { }

	private Vector2 ClampToWindow(PointerEventData data) { }

	public override void OnDrag(PointerEventData data) { }

	public override void OnPointerDown(PointerEventData data) { }

}

