namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Accordion/Accordion Element")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform), typeof(LayoutElement))]
public class AccordionElement : Toggle
{
	[SerializeField]
	private float m_MinHeight; //Field offset: 0x124
	[SerializeField]
	private float m_MinWidth; //Field offset: 0x128
	private Accordion m_Accordion; //Field offset: 0x130
	private RectTransform m_RectTransform; //Field offset: 0x138
	private LayoutElement m_LayoutElement; //Field offset: 0x140
	private readonly TweenRunner<FloatTween> m_FloatTweenRunner; //Field offset: 0x148

	public float MinHeight
	{
		 get { } //Length: 8
	}

	public float MinWidth
	{
		 get { } //Length: 8
	}

	protected AccordionElement() { }

	protected virtual void Awake() { }

	public float get_MinHeight() { }

	public float get_MinWidth() { }

	protected float GetExpandedHeight() { }

	protected float GetExpandedWidth() { }

	public void OnValueChanged(bool state) { }

	protected void SetHeight(float height) { }

	protected void SetWidth(float width) { }

	protected void StartTween(float startFloat, float targetFloat) { }

}

