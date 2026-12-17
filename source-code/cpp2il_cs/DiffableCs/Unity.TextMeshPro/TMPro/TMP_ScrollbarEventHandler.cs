namespace TMPro;

public class TMP_ScrollbarEventHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler
{
	public bool isSelected; //Field offset: 0x20

	public TMP_ScrollbarEventHandler() { }

	[NullableContext(1)]
	public override void OnDeselect(BaseEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerClick(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnSelect(BaseEventData eventData) { }

}

