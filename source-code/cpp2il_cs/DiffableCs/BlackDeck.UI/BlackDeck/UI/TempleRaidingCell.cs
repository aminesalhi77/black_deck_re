namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingCell : MonoBehaviour
{
	[SerializeField]
	private Button button; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<TempleRaidingCell> _onClickHandler; //Field offset: 0x28
	[CompilerGenerated]
	private Vector2Int <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private RectTransform <Rect>k__BackingField; //Field offset: 0x38

	public event Action<TempleRaidingCell> OnClickHandler
	{
		 add { } //Length: 168
		 remove { } //Length: 168
	}

	public bool IsVisible
	{
		 get { } //Length: 40
	}

	public private Vector2Int Position
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private RectTransform Rect
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TempleRaidingCell() { }

	public void add_OnClickHandler(Action<TempleRaidingCell> value) { }

	private void Awake() { }

	public bool get_IsVisible() { }

	[CompilerGenerated]
	public Vector2Int get_Position() { }

	[CompilerGenerated]
	public RectTransform get_Rect() { }

	public void Hide() { }

	private void OnClick() { }

	public void remove_OnClickHandler(Action<TempleRaidingCell> value) { }

	public void ResetElement() { }

	public void Restore() { }

	[CompilerGenerated]
	private void set_Position(Vector2Int value) { }

	[CompilerGenerated]
	private void set_Rect(RectTransform value) { }

	public void Setup(Vector2Int position, Color color, bool isVisible, Action<TempleRaidingCell> onClick) { }

}

