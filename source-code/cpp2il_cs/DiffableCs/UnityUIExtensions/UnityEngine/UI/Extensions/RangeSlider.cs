namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Range Slider", 34)]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class RangeSlider : Selectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement
{
	[NullableContext(0)]
	private enum InteractionState
	{
		Low = 0,
		High = 1,
		Bar = 2,
		None = 3,
	}

	[NullableContext(0)]
	internal class RangeSliderEvent : UnityEvent<Single, Single>
	{

		public RangeSliderEvent() { }

	}

	[SerializeField]
	private RectTransform m_FillRect; //Field offset: 0x100
	[SerializeField]
	private RectTransform m_LowHandleRect; //Field offset: 0x108
	[SerializeField]
	private RectTransform m_HighHandleRect; //Field offset: 0x110
	[SerializeField]
	[Space]
	private float m_MinValue; //Field offset: 0x118
	[SerializeField]
	private float m_MaxValue; //Field offset: 0x11C
	[SerializeField]
	private bool m_WholeNumbers; //Field offset: 0x120
	[SerializeField]
	private float m_LowValue; //Field offset: 0x124
	[SerializeField]
	private float m_HighValue; //Field offset: 0x128
	[SerializeField]
	[Space]
	private RangeSliderEvent m_OnValueChanged; //Field offset: 0x130
	private InteractionState interactionState; //Field offset: 0x138
	private Image m_FillImage; //Field offset: 0x140
	private Transform m_FillTransform; //Field offset: 0x148
	private RectTransform m_FillContainerRect; //Field offset: 0x150
	private Transform m_HighHandleTransform; //Field offset: 0x158
	private RectTransform m_HighHandleContainerRect; //Field offset: 0x160
	private Transform m_LowHandleTransform; //Field offset: 0x168
	private RectTransform m_LowHandleContainerRect; //Field offset: 0x170
	private Vector2 m_LowOffset; //Field offset: 0x178
	private Vector2 m_HighOffset; //Field offset: 0x180
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x188
	private bool m_DelayedUpdateVisuals; //Field offset: 0x189

	public RectTransform FillRect
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public RectTransform HighHandleRect
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public override float HighValue
	{
		 get { } //Length: 160
		 set { } //Length: 20
	}

	public RectTransform LowHandleRect
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public override float LowValue
	{
		 get { } //Length: 160
		 set { } //Length: 20
	}

	public float MaxValue
	{
		 get { } //Length: 8
		 set { } //Length: 172
	}

	public float MinValue
	{
		 get { } //Length: 8
		 set { } //Length: 172
	}

	public float NormalizedHighValue
	{
		 get { } //Length: 228
		 set { } //Length: 56
	}

	public float NormalizedLowValue
	{
		 get { } //Length: 228
		 set { } //Length: 56
	}

	public RangeSliderEvent OnValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private float StepSize
	{
		private get { } //Length: 44
	}

	public bool WholeNumbers
	{
		 get { } //Length: 8
		 set { } //Length: 172
	}

	protected RangeSlider() { }

	private void CalculateBarDrag(PointerEventData eventData, Camera cam) { }

	private float CalculateDrag(PointerEventData eventData, Camera cam, RectTransform containerRect, Vector2 offset) { }

	public RectTransform get_FillRect() { }

	public RectTransform get_HighHandleRect() { }

	public override float get_HighValue() { }

	public RectTransform get_LowHandleRect() { }

	public override float get_LowValue() { }

	public float get_MaxValue() { }

	public float get_MinValue() { }

	public float get_NormalizedHighValue() { }

	public float get_NormalizedLowValue() { }

	public RangeSliderEvent get_OnValueChanged() { }

	private float get_StepSize() { }

	public bool get_WholeNumbers() { }

	public override void GraphicUpdateComplete() { }

	public override void LayoutComplete() { }

	private bool MayDrag(PointerEventData eventData) { }

	protected virtual void OnDidApplyAnimationProperties() { }

	protected virtual void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	protected virtual void OnEnable() { }

	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	public virtual void OnMove(AxisEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnPointerUp(PointerEventData eventData) { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public override void Rebuild(CanvasUpdate executing) { }

	public void set_FillRect(RectTransform value) { }

	public void set_HighHandleRect(RectTransform value) { }

	public override void set_HighValue(float value) { }

	public void set_LowHandleRect(RectTransform value) { }

	public override void set_LowValue(float value) { }

	public void set_MaxValue(float value) { }

	public void set_MinValue(float value) { }

	public void set_NormalizedHighValue(float value) { }

	public void set_NormalizedLowValue(float value) { }

	public void set_OnValueChanged(RangeSliderEvent value) { }

	public void set_WholeNumbers(bool value) { }

	public static bool SetClass(ref T currentValue, T newValue) { }

	private void SetHigh(float input) { }

	protected override void SetHigh(float input, bool sendCallback) { }

	protected override void SetLow(float input, bool sendCallback) { }

	private void SetLow(float input) { }

	[NullableContext(0)]
	public static bool SetStruct(ref T currentValue, T newValue) { }

	public override void SetValueWithoutNotify(float low, float high) { }

	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	protected override void Update() { }

	private void UpdateCachedReferences() { }

	private void UpdateDrag(PointerEventData eventData, Camera cam) { }

	private void UpdateVisuals() { }

}

