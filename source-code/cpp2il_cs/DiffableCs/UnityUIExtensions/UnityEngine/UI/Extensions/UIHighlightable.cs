namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Highlightable Extension")]
[RequireComponent(typeof(RectTransform), typeof(Graphic))]
public class UIHighlightable : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	internal class InteractableChangedEvent : UnityEvent<Boolean>
	{

		public InteractableChangedEvent() { }

	}

	[Nullable(1)]
	private Graphic m_Graphic; //Field offset: 0x20
	private bool m_Highlighted; //Field offset: 0x28
	private bool m_Pressed; //Field offset: 0x29
	[SerializeField]
	[Tooltip("Can this panel be interacted with or is it disabled? (does not affect child components)")]
	private bool m_Interactable; //Field offset: 0x2A
	[SerializeField]
	[Tooltip("Does the panel remain in the pressed state when clicked? (default false)")]
	private bool m_ClickToHold; //Field offset: 0x2B
	[Tooltip("The default color for the panel")]
	public Color NormalColor; //Field offset: 0x2C
	[Tooltip("The color for the panel when a mouse is over it or it is in focus")]
	public Color HighlightedColor; //Field offset: 0x3C
	[Tooltip("The color for the panel when it is clicked/held")]
	public Color PressedColor; //Field offset: 0x4C
	[Tooltip("The color for the panel when it is not interactable (see Interactable)")]
	public Color DisabledColor; //Field offset: 0x5C
	[Nullable(1)]
	[Tooltip("Event for when the panel is enabled / disabled, to enable disabling / enabling of child or other gameobjects")]
	public InteractableChangedEvent OnInteractableChanged; //Field offset: 0x70

	public bool ClickToHold
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool Interactable
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public UIHighlightable() { }

	private void Awake() { }

	public bool get_ClickToHold() { }

	public bool get_Interactable() { }

	[NullableContext(1)]
	private void HighlightInteractable(Graphic graphic) { }

	[NullableContext(1)]
	public override void OnPointerDown(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerEnter(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerExit(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnPointerUp(PointerEventData eventData) { }

	public void set_ClickToHold(bool value) { }

	public void set_Interactable(bool value) { }

}

