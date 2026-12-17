namespace SRF.UI;

[AddComponentMenu("SRF/UI/Flash Graphic")]
[ExecuteInEditMode]
public class FlashGraphic : UIBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public float DecayTime; //Field offset: 0x20
	public Color DefaultColor; //Field offset: 0x24
	public Color FlashColor; //Field offset: 0x34
	[Nullable(1)]
	public Graphic Target; //Field offset: 0x48
	private bool _isHoldingUntilNextPress; //Field offset: 0x50

	public FlashGraphic() { }

	public void Flash() { }

	public void FlashAndHoldUntilNextPress() { }

	protected virtual void OnEnable() { }

	[NullableContext(1)]
	public override void OnPointerDown(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerUp(PointerEventData eventData) { }

}

