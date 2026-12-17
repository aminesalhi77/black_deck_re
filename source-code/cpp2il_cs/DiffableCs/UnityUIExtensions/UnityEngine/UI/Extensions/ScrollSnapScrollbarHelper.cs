namespace UnityEngine.UI.Extensions;

[DisallowMultipleComponent]
public class ScrollSnapScrollbarHelper : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	[Nullable(1)]
	internal IScrollSnap ss; //Field offset: 0x20

	public ScrollSnapScrollbarHelper() { }

	[NullableContext(1)]
	public override void OnBeginDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnEndDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerDown(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerUp(PointerEventData eventData) { }

	private void OnScrollBarDown() { }

	private void OnScrollBarUp() { }

}

