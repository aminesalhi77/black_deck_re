namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PositionIcon : BaseElement
{
	private const string BackNamePrefix = "arena_position_back_"; //Field offset: 0x0
	[SerializeField]
	private DownloadImage backIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text positionText; //Field offset: 0x38
	private readonly Dictionary<Int32, String> BackNames; //Field offset: 0x40

	public PositionIcon() { }

	public virtual void ResetElement() { }

	public void SetPositionText(string position) { }

	public void Setup(int position, bool isSetPositionText = true) { }

}

