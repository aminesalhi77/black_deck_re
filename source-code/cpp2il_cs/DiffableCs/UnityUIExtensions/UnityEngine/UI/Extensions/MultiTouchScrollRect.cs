namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/MultiTouchScrollRect")]
[Nullable(0)]
[NullableContext(1)]
public class MultiTouchScrollRect : ScrollRect
{
	private int pid; //Field offset: 0x130

	public MultiTouchScrollRect() { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	public virtual void OnDrag(PointerEventData eventData) { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

}

