namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingTutorial : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x20
	[SerializeField]
	private RectTransform pointer; //Field offset: 0x28
	[SerializeField]
	private RectTransform topLayer; //Field offset: 0x30
	[SerializeField]
	private RectTransform fingerRect; //Field offset: 0x38
	[Nullable(2)]
	private TempleRaidingCell _cell; //Field offset: 0x40
	private Transform _cellParent; //Field offset: 0x48
	private Sequence _fingerAnimation; //Field offset: 0x50

	public bool IsVisible
	{
		 get { } //Length: 96
	}

	public TempleRaidingTutorial() { }

	[CompilerGenerated]
	private void <OnCellClickHandler>b__12_0() { }

	private void Awake() { }

	public bool get_IsVisible() { }

	private void OnCellClickHandler(TempleRaidingCell cell) { }

	public void ResetElement() { }

	public void Setup(TempleRaidingCell cell) { }

	private void StartTween() { }

}

