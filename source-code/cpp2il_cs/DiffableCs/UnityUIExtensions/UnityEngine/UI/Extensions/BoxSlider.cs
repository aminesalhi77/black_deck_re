namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/BoxSlider")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class BoxSlider : Selectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement
{
	[NullableContext(0)]
	private enum Axis
	{
		Horizontal = 0,
		Vertical = 1,
	}

	[NullableContext(0)]
	internal class BoxSliderEvent : UnityEvent<Single, Single>
	{

		public BoxSliderEvent() { }

	}

	[NullableContext(0)]
	internal enum Direction
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3,
	}

	[SerializeField]
	private RectTransform m_HandleRect; //Field offset: 0x100
	[SerializeField]
	[Space(6)]
	private float m_MinValue; //Field offset: 0x108
	[SerializeField]
	private float m_MaxValue; //Field offset: 0x10C
	[SerializeField]
	private bool m_WholeNumbers; //Field offset: 0x110
	[SerializeField]
	private float m_ValueX; //Field offset: 0x114
	[SerializeField]
	private float m_ValueY; //Field offset: 0x118
	[SerializeField]
	[Space(6)]
	private BoxSliderEvent m_OnValueChanged; //Field offset: 0x120
	private Transform m_HandleTransform; //Field offset: 0x128
	private RectTransform m_HandleContainerRect; //Field offset: 0x130
	private Vector2 m_Offset; //Field offset: 0x138
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x140

	public RectTransform HandleRect
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public float MaxValue
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public float MinValue
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public float NormalizedValueX
	{
		 get { } //Length: 216
		 set { } //Length: 48
	}

	public float NormalizedValueY
	{
		 get { } //Length: 216
		 set { } //Length: 48
	}

	public BoxSliderEvent OnValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private float StepSize
	{
		private get { } //Length: 44
	}

	public float ValueX
	{
		 get { } //Length: 160
		 set { } //Length: 8
	}

	public float ValueY
	{
		 get { } //Length: 160
		 set { } //Length: 8
	}

	public bool WholeNumbers
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	protected BoxSlider() { }

	private bool CanDrag(PointerEventData eventData) { }

	public RectTransform get_HandleRect() { }

	public float get_MaxValue() { }

	public float get_MinValue() { }

	public float get_NormalizedValueX() { }

	public float get_NormalizedValueY() { }

	public BoxSliderEvent get_OnValueChanged() { }

	private float get_StepSize() { }

	public float get_ValueX() { }

	public float get_ValueY() { }

	public bool get_WholeNumbers() { }

	public override void GraphicUpdateComplete() { }

	public override void LayoutComplete() { }

	protected virtual void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	protected virtual void OnEnable() { }

	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public override void Rebuild(CanvasUpdate executing) { }

	public void set_HandleRect(RectTransform value) { }

	public void set_MaxValue(float value) { }

	public void set_MinValue(float value) { }

	public void set_NormalizedValueX(float value) { }

	public void set_NormalizedValueY(float value) { }

	public void set_OnValueChanged(BoxSliderEvent value) { }

	public void set_ValueX(float value) { }

	public void set_ValueY(float value) { }

	public void set_WholeNumbers(bool value) { }

	public static bool SetClass(ref T currentValue, T newValue) { }

	[NullableContext(0)]
	public static bool SetStruct(ref T currentValue, T newValue) { }

	private void SetX(float input) { }

	private void SetX(float input, bool sendCallback) { }

	private void SetY(float input) { }

	private void SetY(float input, bool sendCallback) { }

	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	private void UpdateCachedReferences() { }

	private void UpdateDrag(PointerEventData eventData, Camera cam) { }

	private void UpdateVisuals() { }

}

