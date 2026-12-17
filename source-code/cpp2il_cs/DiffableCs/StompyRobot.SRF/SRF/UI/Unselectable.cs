namespace SRF.UI;

[AddComponentMenu("SRF/UI/Unselectable")]
public sealed class Unselectable : SRMonoBehaviour, ISelectHandler, IEventSystemHandler
{
	private bool _suspectedSelected; //Field offset: 0x30

	public Unselectable() { }

	[NullableContext(1)]
	public override void OnSelect(BaseEventData eventData) { }

	private void Update() { }

}

