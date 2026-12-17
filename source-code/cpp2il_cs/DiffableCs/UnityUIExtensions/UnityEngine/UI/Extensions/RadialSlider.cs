namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Radial Slider")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(Image))]
public class RadialSlider : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal class RadialSliderTextValueChangedEvent : UnityEvent<String>
	{

		public RadialSliderTextValueChangedEvent() { }

	}

	[NullableContext(0)]
	internal class RadialSliderValueChangedEvent : UnityEvent<Int32>
	{

		public RadialSliderValueChangedEvent() { }

	}

	private bool isPointerDown; //Field offset: 0x20
	private bool isPointerReleased; //Field offset: 0x21
	private bool lerpInProgress; //Field offset: 0x22
	private Vector2 m_localPos; //Field offset: 0x24
	private Vector2 m_screenPos; //Field offset: 0x2C
	private float m_targetAngle; //Field offset: 0x34
	private float m_lerpTargetAngle; //Field offset: 0x38
	private float m_startAngle; //Field offset: 0x3C
	private float m_currentLerpTime; //Field offset: 0x40
	private float m_lerpTime; //Field offset: 0x44
	private Camera m_eventCamera; //Field offset: 0x48
	private Image m_image; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Radial Gradient Start Color")]
	private Color m_startColor; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Radial Gradient End Color")]
	private Color m_endColor; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Move slider absolute or use Lerping?\nDragging only supported with absolute")]
	private bool m_lerpToTarget; //Field offset: 0x78
	[SerializeField]
	[Tooltip("Curve to apply to the Lerp\nMust be set to enable Lerp")]
	private AnimationCurve m_lerpCurve; //Field offset: 0x80
	[SerializeField]
	[Tooltip("Event fired when value of control changes, outputs an INT angle value")]
	private RadialSliderValueChangedEvent _onValueChanged; //Field offset: 0x88
	[SerializeField]
	[Tooltip("Event fired when value of control changes, outputs a TEXT angle value")]
	private RadialSliderTextValueChangedEvent _onTextValueChanged; //Field offset: 0x90

	public float Angle
	{
		 get { } //Length: 40
		 set { } //Length: 28
	}

	public Color EndColor
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public AnimationCurve LerpCurve
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public bool LerpInProgress
	{
		 get { } //Length: 8
	}

	public bool LerpToTarget
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public RadialSliderTextValueChangedEvent onTextValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RadialSliderValueChangedEvent onValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Image RadialImage
	{
		 get { } //Length: 232
	}

	public Color StartColor
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float Value
	{
		 get { } //Length: 28
		 set { } //Length: 16
	}

	public RadialSlider() { }

	private void Awake() { }

	public float get_Angle() { }

	public Color get_EndColor() { }

	public AnimationCurve get_LerpCurve() { }

	public bool get_LerpInProgress() { }

	public bool get_LerpToTarget() { }

	public RadialSliderTextValueChangedEvent get_onTextValueChanged() { }

	public RadialSliderValueChangedEvent get_onValueChanged() { }

	public Image get_RadialImage() { }

	public Color get_StartColor() { }

	public float get_Value() { }

	private float GetAngleFromMousePoint() { }

	private void NotifyValueChanged() { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void set_Angle(float value) { }

	public void set_EndColor(Color value) { }

	public void set_LerpCurve(AnimationCurve value) { }

	public void set_LerpToTarget(bool value) { }

	public void set_onTextValueChanged(RadialSliderTextValueChangedEvent value) { }

	public void set_onValueChanged(RadialSliderValueChangedEvent value) { }

	public void set_StartColor(Color value) { }

	public void set_Value(float value) { }

	private void StartLerp(float targetAngle) { }

	private void Update() { }

	private void UpdateRadialImage(float targetAngle) { }

}

