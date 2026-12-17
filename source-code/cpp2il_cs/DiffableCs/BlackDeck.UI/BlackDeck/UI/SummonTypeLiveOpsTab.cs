namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonTypeLiveOpsTab : SummonTypeTab
{
	[SerializeField]
	private DownloadImage chipIcon; //Field offset: 0x78
	[SerializeField]
	private GameObject chipCountState; //Field offset: 0x80
	[SerializeField]
	private GameObject chipState; //Field offset: 0x88

	public SummonTypeLiveOpsTab() { }

	public virtual void ResetElement() { }

	public virtual void Setup(string summonType, string localizationKey, string iconName, int amount) { }

}

