namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI_Knob")]
[RequireComponent(typeof(Image))]
public class UI_Knob : Selectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IInitializePotentialDragHandler
{
	internal enum Direction
	{
		CW = 0,
		CCW = 1,
	}

	[Tooltip("Direction of rotation CW - clockwise, CCW - counterClockwise")]
	public Direction direction; //Field offset: 0x100
	[HideInInspector]
	public float KnobValue; //Field offset: 0x104
	[Tooltip("Max value of the knob, maximum RAW output value knob can reach, overrides snap step, IF set to 0 or higher than loops, max value will be set by loops")]
	public float MaxValue; //Field offset: 0x108
	[Tooltip("How many rotations knob can do, if higher than max value, the latter will limit max value")]
	public int Loops; //Field offset: 0x10C
	[Tooltip("Clamp output value between 0 and 1, useful with loops > 1")]
	public bool ClampOutput01; //Field offset: 0x110
	[Tooltip("snap to position?")]
	public bool SnapToPosition; //Field offset: 0x111
	[Tooltip("Number of positions to snap")]
	public int SnapStepsPerLoop; //Field offset: 0x114
	[Nullable(1)]
	[Tooltip("Parent touch area to extend the touch radius")]
	public RectTransform ParentTouchMask; //Field offset: 0x118
	[Tooltip("Default background color of the touch mask. Defaults as transparent")]
	public Color MaskBackground; //Field offset: 0x120
	[Nullable(1)]
	[Space(30)]
	public KnobFloatValueEvent OnValueChanged; //Field offset: 0x130
	private float _currentLoops; //Field offset: 0x138
	private float _previousValue; //Field offset: 0x13C
	private float _initAngle; //Field offset: 0x140
	private float _currentAngle; //Field offset: 0x144
	private Vector2 _currentVector; //Field offset: 0x148
	private Quaternion _initRotation; //Field offset: 0x150
	private bool _canDrag; //Field offset: 0x160
	private bool _screenSpaceOverlay; //Field offset: 0x161

	public UI_Knob() { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <CheckForParentTouchMask>b__21_0(BaseEventData data) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <CheckForParentTouchMask>b__21_1(BaseEventData data) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <CheckForParentTouchMask>b__21_2(BaseEventData data) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <CheckForParentTouchMask>b__21_3(BaseEventData data) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private void <CheckForParentTouchMask>b__21_4(BaseEventData data) { }

	protected virtual void Awake() { }

	private void CheckForParentTouchMask() { }

	private void InvokeEvents(float value) { }

	[NullableContext(1)]
	public override void OnDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	[NullableContext(1)]
	public virtual void OnPointerDown(PointerEventData eventData) { }

	[NullableContext(1)]
	public virtual void OnPointerEnter(PointerEventData eventData) { }

	[NullableContext(1)]
	public virtual void OnPointerExit(PointerEventData eventData) { }

	[NullableContext(1)]
	public virtual void OnPointerUp(PointerEventData eventData) { }

	public void SetKnobValue(float value, int loops = 0) { }

	private void SnapToPositionValue(ref float knobValue) { }

	protected virtual void Start() { }

	private void UpdateKnobValue() { }

}

