namespace BlackDeck.UI;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class ScaleByParentSize : MonoBehaviour
{
	[SerializeField]
	private RectTransform parent; //Field offset: 0x20
	[SerializeField]
	private Vector2 startSize; //Field offset: 0x28
	[SerializeField]
	[Space]
	private List<RectTransform> objects; //Field offset: 0x30

	public ScaleByParentSize() { }

	private void OnEnable() { }

	private void UpdateScale() { }

}

