namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MoveYAnimation : MonoBehaviour
{
	[SerializeField]
	private float _deltaYUp; //Field offset: 0x20
	[SerializeField]
	[Space]
	private float _time; //Field offset: 0x24
	[SerializeField]
	private float _idleTime; //Field offset: 0x28
	private RectTransform _rect; //Field offset: 0x30
	private Sequence _moveYAnimation; //Field offset: 0x38
	private Vector2 _baseAnchoredPosition; //Field offset: 0x40

	public MoveYAnimation() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

