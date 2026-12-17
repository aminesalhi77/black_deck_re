namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Bound Tooltip/Bound Tooltip Trigger")]
public class BoundTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	[Nullable(1)]
	[TextArea]
	public string text; //Field offset: 0x20
	public bool useMousePosition; //Field offset: 0x28
	public Vector3 offset; //Field offset: 0x2C

	public BoundTooltipTrigger() { }

	[NullableContext(1)]
	public override void OnDeselect(BaseEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerEnter(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerExit(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnSelect(BaseEventData eventData) { }

	private void StartHover(Vector3 position) { }

	private void StopHover() { }

}

