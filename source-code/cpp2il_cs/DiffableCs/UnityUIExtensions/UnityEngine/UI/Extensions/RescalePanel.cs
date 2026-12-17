namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/RescalePanels/RescalePanel")]
[Nullable(0)]
[NullableContext(1)]
public class RescalePanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler
{
	public Vector2 minSize; //Field offset: 0x20
	public Vector2 maxSize; //Field offset: 0x28
	private RectTransform rectTransform; //Field offset: 0x30
	private Transform goTransform; //Field offset: 0x38
	private Vector2 currentPointerPosition; //Field offset: 0x40
	private Vector2 previousPointerPosition; //Field offset: 0x48
	private RectTransform thisRectTransform; //Field offset: 0x50
	private Vector2 sizeDelta; //Field offset: 0x58

	public RescalePanel() { }

	private void Awake() { }

	public override void OnDrag(PointerEventData data) { }

	public override void OnPointerDown(PointerEventData data) { }

}

