namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class WheelOfFortuneShineEffect : MonoBehaviour
{
	[SerializeField]
	private RectTransform[] targets; //Field offset: 0x20
	[SerializeField]
	private float delay; //Field offset: 0x28
	[SerializeField]
	private float duration; //Field offset: 0x2C
	[SerializeField]
	private Vector3 from; //Field offset: 0x30
	[SerializeField]
	private Vector3 to; //Field offset: 0x3C
	private Sequence _tween; //Field offset: 0x48

	public WheelOfFortuneShineEffect() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void SetStartPosition() { }

}

