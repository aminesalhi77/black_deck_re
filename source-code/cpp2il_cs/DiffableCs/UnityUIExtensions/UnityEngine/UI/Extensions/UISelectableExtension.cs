namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Selectable Extension")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Selectable))]
public class UISelectableExtension : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[NullableContext(0)]
	internal class UIButtonEvent : UnityEvent<InputButton>
	{

		public UIButtonEvent() { }

	}

	[Tooltip("Event that fires when a button is initially pressed down")]
	public UIButtonEvent OnButtonPress; //Field offset: 0x20
	[Tooltip("Event that fires when a button is released")]
	public UIButtonEvent OnButtonRelease; //Field offset: 0x28
	[Tooltip("Event that continually fires while a button is held down")]
	public UIButtonEvent OnButtonHeld; //Field offset: 0x30
	private bool _pressed; //Field offset: 0x38
	private PointerEventData _heldEventData; //Field offset: 0x40

	public UISelectableExtension() { }

	private void OnDisable() { }

	public void TestClicked() { }

	public void TestHold() { }

	public void TestPressed() { }

	public void TestReleased() { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(PointerEventData eventData) { }

	private void Update() { }

}

