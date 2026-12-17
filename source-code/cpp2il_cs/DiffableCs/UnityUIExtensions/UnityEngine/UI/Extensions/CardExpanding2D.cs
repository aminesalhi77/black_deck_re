namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class CardExpanding2D : MonoBehaviour
{
	[SerializeField]
	private float lerpSpeed; //Field offset: 0x20
	[SerializeField]
	private RectTransform buttonRect; //Field offset: 0x28
	private Vector2 closeButtonMin; //Field offset: 0x30
	private Vector2 closeButtonMax; //Field offset: 0x38
	[SerializeField]
	private Vector2 cardSize; //Field offset: 0x40
	[SerializeField]
	private Vector2 pageSize; //Field offset: 0x48
	private Vector2 cardCenter; //Field offset: 0x50
	private Vector2 pageCenter; //Field offset: 0x58
	private Vector2 cardMin; //Field offset: 0x60
	private Vector2 cardMax; //Field offset: 0x68
	private Vector2 pageMin; //Field offset: 0x70
	private Vector2 pageMax; //Field offset: 0x78
	private RectTransform rectTrans; //Field offset: 0x80
	private int animationActive; //Field offset: 0x88

	public CardExpanding2D() { }

	private void Start() { }

	public void ToggleCard() { }

	private void Update() { }

}

