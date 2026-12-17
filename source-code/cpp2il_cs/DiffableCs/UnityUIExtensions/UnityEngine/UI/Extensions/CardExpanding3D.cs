namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class CardExpanding3D : MonoBehaviour
{
	[SerializeField]
	private float lerpSpeed; //Field offset: 0x20
	[SerializeField]
	private float cornerSize; //Field offset: 0x24
	[Header("Parts")]
	public RectTransform[] cardCorners; //Field offset: 0x28
	public RectTransform[] cardEdges; //Field offset: 0x30
	public RectTransform cardCenter; //Field offset: 0x38
	[Header("Card Info")]
	[Tooltip("Positions and sizes card to its current transform.")]
	public bool cardAutoSize; //Field offset: 0x40
	public Vector2 cardSize; //Field offset: 0x44
	public Vector2 cardPosition; //Field offset: 0x4C
	[Range(1, 96)]
	public int cardSuperness; //Field offset: 0x54
	[Header("Page Info")]
	[Tooltip("Positions and sizes the page to the top third of the screen.")]
	public bool pageAutoSize; //Field offset: 0x58
	public Vector2 pageSize; //Field offset: 0x5C
	public Vector2 pagePosition; //Field offset: 0x64
	[Range(1, 96)]
	public int pageSuperness; //Field offset: 0x6C
	private int animationActive; //Field offset: 0x70
	private Vector2[] nextCornerPos; //Field offset: 0x78
	private Vector2[] nextEdgePos; //Field offset: 0x80
	private Vector2[] nextEdgeScale; //Field offset: 0x88
	private Vector2 nextCenterScale; //Field offset: 0x90
	private Vector2 nextPos; //Field offset: 0x98
	private int nextSuperness; //Field offset: 0xA0
	private RectTransform rect; //Field offset: 0xA8
	private Vector2 nextMin; //Field offset: 0xB0
	private Vector2 nextMax; //Field offset: 0xB8

	public CardExpanding3D() { }

	private void Start() { }

	public void ToggleCard() { }

	private void Update() { }

}

