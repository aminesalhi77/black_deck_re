namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadLevelItem : BaseElement
{
	private const int flagLevelIndex = 0; //Field offset: 0x0
	[SerializeField]
	private Image outlineImage; //Field offset: 0x30
	[SerializeField]
	private Image backgroundImage; //Field offset: 0x38
	[SerializeField]
	private Image blinkImage; //Field offset: 0x40
	[SerializeField]
	private TMP_Text text; //Field offset: 0x48
	[SerializeField]
	private GameObject flagState; //Field offset: 0x50
	[SerializeField]
	private GameObject defaultState; //Field offset: 0x58

	public TrophyRoadLevelItem() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigTrophyRoad config, int index = 0) { }

}

