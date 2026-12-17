namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StretchScaleController : BaseElement
{
	[SerializeField]
	private RectTransform scaleTransform; //Field offset: 0x30
	[SerializeField]
	private bool scaleHorizontal; //Field offset: 0x38
	private Vector2 _startSize; //Field offset: 0x3C
	private Vector2 _rectSize; //Field offset: 0x44
	private readonly Vector3[] _corners; //Field offset: 0x50

	public StretchScaleController() { }

	public virtual void OnCreate() { }

	private void OnEnable() { }

	private void OnRectTransformDimensionsChange() { }

	private void UpdateScale() { }

}

