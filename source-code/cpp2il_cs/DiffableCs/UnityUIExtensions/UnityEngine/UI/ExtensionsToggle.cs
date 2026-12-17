namespace UnityEngine.UI;

[AddComponentMenu("UI/Extensions/Extensions Toggle", 31)]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class ExtensionsToggle : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement
{
	[NullableContext(0)]
	internal class ToggleEvent : UnityEvent<Boolean>
	{

		public ToggleEvent() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal class ToggleEventObject : UnityEvent<ExtensionsToggle>
	{

		public ToggleEventObject() { }

	}

	[NullableContext(0)]
	internal enum ToggleTransition
	{
		None = 0,
		Fade = 1,
	}

	public string UniqueID; //Field offset: 0x100
	public ToggleTransition toggleTransition; //Field offset: 0x108
	public Graphic graphic; //Field offset: 0x110
	[SerializeField]
	private ExtensionsToggleGroup m_Group; //Field offset: 0x118
	[Tooltip("Use this event if you only need the bool state of the toggle that was changed")]
	public ToggleEvent onValueChanged; //Field offset: 0x120
	[Tooltip("Use this event if you need access to the toggle that was changed")]
	public ToggleEventObject onToggleChanged; //Field offset: 0x128
	[FormerlySerializedAs("m_IsActive")]
	[SerializeField]
	[Tooltip("Is the toggle currently on or off?")]
	private bool m_IsOn; //Field offset: 0x130

	public ExtensionsToggleGroup Group
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	public bool IsOn
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	protected ExtensionsToggle() { }

	public ExtensionsToggleGroup get_Group() { }

	public bool get_IsOn() { }

	public override void GraphicUpdateComplete() { }

	private void InternalToggle() { }

	public override void LayoutComplete() { }

	protected virtual void OnDidApplyAnimationProperties() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnSubmit(BaseEventData eventData) { }

	private void PlayEffect(bool instant) { }

	public override void Rebuild(CanvasUpdate executing) { }

	private void Set(bool value) { }

	private void Set(bool value, bool sendCallback) { }

	public void set_Group(ExtensionsToggleGroup value) { }

	public void set_IsOn(bool value) { }

	private void SetToggleGroup(ExtensionsToggleGroup newGroup, bool setMemberValue) { }

	protected virtual void Start() { }

	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

}

