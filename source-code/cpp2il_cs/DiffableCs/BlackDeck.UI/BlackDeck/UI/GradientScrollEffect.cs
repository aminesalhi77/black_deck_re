namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GradientScrollEffect : MonoBehaviour
{
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x20
	[SerializeField]
	private UIGradient gradient; //Field offset: 0x28
	[SerializeField]
	private Color[] colors; //Field offset: 0x30
	[SerializeField]
	private bool isDirected; //Field offset: 0x38

	public GradientScrollEffect() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValueChangedHandler(Vector2 value) { }

	private void UpdateScrollPosition(float value) { }

}

