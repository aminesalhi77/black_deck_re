namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class WheelOfFortuneWing : MonoBehaviour
{
	[SerializeField]
	private Vector3 endValue; //Field offset: 0x20
	[SerializeField]
	private float duration; //Field offset: 0x2C
	[SerializeField]
	private AnimationCurve curve; //Field offset: 0x30
	private Quaternion _defaultRotation; //Field offset: 0x38
	private Tween _tween; //Field offset: 0x48

	public WheelOfFortuneWing() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

