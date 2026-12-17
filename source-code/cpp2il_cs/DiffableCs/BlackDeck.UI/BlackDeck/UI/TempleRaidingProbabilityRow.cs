namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingProbabilityRow : BaseElement
{
	[SerializeField]
	private DownloadImage itemIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text quantityLabel; //Field offset: 0x38
	[SerializeField]
	private TMP_Text probabilityLabel; //Field offset: 0x40

	public TempleRaidingProbabilityRow() { }

	public virtual void ResetElement() { }

	public void Setup(IDataLootConfig data, float probability) { }

}

