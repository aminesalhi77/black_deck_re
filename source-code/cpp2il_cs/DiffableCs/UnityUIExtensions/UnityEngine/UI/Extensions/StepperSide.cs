namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Selectable))]
public class StepperSide : UIBehaviour, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
	internal Sprite cutSprite; //Field offset: 0x20

	private Selectable button
	{
		private get { } //Length: 72
	}

	private bool leftmost
	{
		private get { } //Length: 148
	}

	private Stepper stepper
	{
		private get { } //Length: 72
	}

	protected StepperSide() { }

	private void AdjustSprite(bool restore) { }

	private Selectable get_button() { }

	private bool get_leftmost() { }

	private Stepper get_stepper() { }

	public override void OnDeselect(BaseEventData eventData) { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public override void OnSelect(BaseEventData eventData) { }

	public override void OnSubmit(BaseEventData eventData) { }

	private void Press() { }

}

