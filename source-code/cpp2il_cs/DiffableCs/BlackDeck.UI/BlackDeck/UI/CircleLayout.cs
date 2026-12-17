namespace BlackDeck.UI;

public class CircleLayout : MonoBehaviour
{
	[SerializeField]
	private Direction direction; //Field offset: 0x20
	[SerializeField]
	private float radius; //Field offset: 0x24
	[SerializeField]
	private float offset; //Field offset: 0x28

	public CircleLayout() { }

	private void OnValidate() { }

	[NullableContext(1)]
	private void UpdateDirection(Transform child) { }

	public void UpdateLayout() { }

}

