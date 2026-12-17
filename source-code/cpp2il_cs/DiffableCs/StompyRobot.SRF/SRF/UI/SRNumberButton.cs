namespace SRF.UI;

[AddComponentMenu("SRF/UI/SRNumberButton")]
public class SRNumberButton : Button, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
	private const float ExtraThreshold = 3; //Field offset: 0x0
	public const float Delay = 0.4; //Field offset: 0x0
	private float _delayTime; //Field offset: 0x108
	private float _downTime; //Field offset: 0x10C
	private bool _isDown; //Field offset: 0x110
	public double Amount; //Field offset: 0x118
	[Nullable(1)]
	public SRNumberSpinner TargetField; //Field offset: 0x120

	public SRNumberButton() { }

	private void Apply() { }

	[NullableContext(1)]
	public virtual void OnPointerDown(PointerEventData eventData) { }

	[NullableContext(1)]
	public virtual void OnPointerUp(PointerEventData eventData) { }

	protected override void Update() { }

}

