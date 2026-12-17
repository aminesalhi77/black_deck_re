namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class FragmentInfoChanceItem : PoolElement
{
	[SerializeField]
	private TMP_Text chanceText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text dropCountText; //Field offset: 0x58
	[SerializeField]
	private DownloadImage rarityImage; //Field offset: 0x60

	public FragmentInfoChanceItem() { }

	public virtual void ResetElement() { }

	public void Setup(string chanceText, string dropCountText, string spriteName) { }

}

