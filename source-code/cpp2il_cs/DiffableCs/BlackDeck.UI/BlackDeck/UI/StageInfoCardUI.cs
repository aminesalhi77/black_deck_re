namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StageInfoCardUI : CardBaseUI
{
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0x90
	[SerializeField]
	private RectTransform attackTypeIconRect; //Field offset: 0x98
	[SerializeField]
	private PanelCardRarity cardRarity; //Field offset: 0xA0
	[SerializeField]
	[Space]
	private GameObject infoPanel; //Field offset: 0xA8
	[SerializeField]
	private GameObject bossLabel; //Field offset: 0xB0
	[SerializeField]
	private GameObject dungeonBossLabel; //Field offset: 0xB8
	[SerializeField]
	private GameObject heroFrameState; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private DefaultButton button; //Field offset: 0xC8
	[CompilerGenerated]
	private IDeckCard <Card>k__BackingField; //Field offset: 0xD0

	public IDeckCard Card
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public StageInfoCardUI() { }

	[CompilerGenerated]
	public IDeckCard get_Card() { }

	public void OnButtonClick() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	public void set_Card(IDeckCard value) { }

	public void Setup(IDeckCard card, bool showIconClass, bool bigIconClass, Nullable<Vector2> cardSize = null) { }

}

