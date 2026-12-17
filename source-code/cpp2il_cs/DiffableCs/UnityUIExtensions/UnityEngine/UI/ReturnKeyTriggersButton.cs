namespace UnityEngine.UI;

[AddComponentMenu("UI/Extensions/Return Key Trigger")]
[RequireComponent(typeof(InputField))]
public class ReturnKeyTriggersButton : MonoBehaviour, ISubmitHandler, IEventSystemHandler
{
	[Nullable(1)]
	private EventSystem _system; //Field offset: 0x20
	[Nullable(1)]
	public Button button; //Field offset: 0x28
	private bool highlight; //Field offset: 0x30
	public float highlightDuration; //Field offset: 0x34

	public ReturnKeyTriggersButton() { }

	[NullableContext(1)]
	public override void OnSubmit(BaseEventData eventData) { }

	private void RemoveHighlight() { }

	private void Start() { }

}

