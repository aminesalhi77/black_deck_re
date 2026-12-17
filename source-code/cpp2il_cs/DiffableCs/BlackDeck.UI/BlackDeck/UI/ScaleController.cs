namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ScaleController : MonoBehaviour
{
	[SerializeField]
	private RectTransform rect; //Field offset: 0x20
	[SerializeField]
	private Vector2 startSize; //Field offset: 0x28
	[SerializeField]
	private List<TransformImage> childs; //Field offset: 0x30
	private bool _isInit; //Field offset: 0x38
	private Vector2 _save; //Field offset: 0x3C

	public ScaleController() { }

	private float GetScaleTotal(float scale, float startScale, float coefficient) { }

	private void Init() { }

	private void OnEnable() { }

	private void OnRectTransformDimensionsChange() { }

	private void SetScale(float scale) { }

	private void Update() { }

	private void UpdateScale() { }

}

